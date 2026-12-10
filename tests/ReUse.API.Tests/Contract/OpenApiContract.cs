using System.Globalization;
using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Nodes;
using Json.Schema;
using YamlDotNet.RepresentationModel;

namespace ReUse.API.Tests.Contract;

/// <summary>
/// Charge openapi.yaml (à la racine du dépôt) et vérifie qu'une réponse HTTP réelle
/// respecte le contrat : statut déclaré, type de média déclaré, corps conforme au schéma.
/// </summary>
public sealed class OpenApiContract
{
    private static readonly Uri DocumentUri = new("https://reuse.test/openapi.json");
    private static readonly Lazy<OpenApiContract> Lazy = new(() => new OpenApiContract());

    private readonly JsonNode _document;
    private readonly BuildOptions _buildOptions;

    public static OpenApiContract Instance => Lazy.Value;

    private OpenApiContract()
    {
        var yaml = new YamlStream();
        using (var reader = File.OpenText(FindContractFile()))
        {
            yaml.Load(reader);
        }
        _document = ToJson(yaml.Documents[0].RootNode)!;

        var registry = new SchemaRegistry();
        using var json = JsonDocument.Parse(_document.ToJsonString());
        registry.Register(DocumentUri, new JsonElementBaseDocument(json.RootElement.Clone(), DocumentUri));
        _buildOptions = new BuildOptions { SchemaRegistry = registry };
    }

    /// <summary>
    /// Vérifie la réponse à l'opération <paramref name="method"/> <paramref name="pathTemplate"/>
    /// (chemin tel qu'écrit dans le contrat, ex. <c>/items/{id}</c>). Renvoie le corps lu.
    /// </summary>
    public async Task<JsonElement> AssertConformsAsync(HttpResponseMessage response, string method, string pathTemplate)
    {
        var status = ((int)response.StatusCode).ToString(CultureInfo.InvariantCulture);
        var operationPointer = $"/paths/{Escape(pathTemplate)}/{method.ToLowerInvariant()}";

        var responses = _document["paths"]?[pathTemplate]?[method.ToLowerInvariant()]?["responses"]
            ?? throw new Xunit.Sdk.XunitException($"Opération absente du contrat : {method} {pathTemplate}");

        var responsePointer = $"{operationPointer}/responses/{status}";
        var declared = responses[status]
            ?? throw new Xunit.Sdk.XunitException($"Statut {status} non déclaré pour {method} {pathTemplate}.");
        if (declared["$ref"]?.GetValue<string>() is { } reference)
        {
            responsePointer = reference.TrimStart('#');
            declared = Resolve(responsePointer);
        }

        var mediaType = response.Content.Headers.ContentType?.MediaType
            ?? throw new Xunit.Sdk.XunitException("La réponse n'a pas d'en-tête Content-Type.");
        var content = declared["content"]?[mediaType]
            ?? throw new Xunit.Sdk.XunitException(
                $"Type de média {mediaType} non déclaré pour la réponse {status} de {method} {pathTemplate}.");
        Assert.NotNull(content["schema"]);

        var schemaPointer = $"{responsePointer}/content/{Escape(mediaType)}/schema";
        // Le fragment d'URI est décodé : « + » (application/problem+json) doit être encodé.
        var fragment = schemaPointer.Replace("+", "%2B");
        var schema = JsonSchema.FromText(
            $$"""{ "$ref": "{{DocumentUri}}#{{fragment}}" }""", _buildOptions);

        var body = await response.Content.ReadAsStringAsync();
        using var json = JsonDocument.Parse(body);
        var result = schema.Evaluate(json.RootElement, new EvaluationOptions
        {
            OutputFormat = OutputFormat.List,
            RequireFormatValidation = true,
        });

        if (!result.IsValid)
        {
            var errors = (result.Details ?? [])
                .Where(detail => detail.Errors is { Count: > 0 })
                .SelectMany(detail => detail.Errors!.Select(error => $"{detail.InstanceLocation} : {error.Value}"));
            throw new Xunit.Sdk.XunitException(
                $"La réponse {status} de {method} {pathTemplate} ne respecte pas le contrat :\n{string.Join("\n", errors)}\n{body}");
        }

        return json.RootElement.Clone();
    }

    private JsonNode Resolve(string pointer)
    {
        JsonNode? node = _document;
        foreach (var segment in pointer.Trim('/').Split('/'))
        {
            node = node?[segment.Replace("~1", "/").Replace("~0", "~")];
        }
        return node ?? throw new Xunit.Sdk.XunitException($"Référence introuvable : #{pointer}");
    }

    private static string Escape(string segment) => segment.Replace("~", "~0").Replace("/", "~1");

    private static string FindContractFile()
    {
        for (var dir = new DirectoryInfo(AppContext.BaseDirectory); dir is not null; dir = dir.Parent)
        {
            var candidate = Path.Combine(dir.FullName, "openapi.yaml");
            if (File.Exists(candidate)) return candidate;
        }
        throw new FileNotFoundException("openapi.yaml introuvable au-dessus du dossier des tests.");
    }

    /// <summary>YAML → JSON, en gardant les types des scalaires non quotés (nombres, booléens, null).</summary>
    private static JsonNode? ToJson(YamlNode node) => node switch
    {
        YamlMappingNode map => new JsonObject(map.Children.Select(child =>
            KeyValuePair.Create(((YamlScalarNode)child.Key).Value!, ToJson(child.Value)))),
        YamlSequenceNode sequence => new JsonArray(sequence.Children.Select(ToJson).ToArray()),
        YamlScalarNode { Style: not YamlDotNet.Core.ScalarStyle.Plain } scalar => JsonValue.Create(scalar.Value),
        YamlScalarNode scalar => scalar.Value switch
        {
            null or "" or "~" or "null" => null,
            "true" => JsonValue.Create(true),
            "false" => JsonValue.Create(false),
            var text when long.TryParse(text, NumberStyles.Integer, CultureInfo.InvariantCulture, out var integer)
                => JsonValue.Create(integer),
            var text when double.TryParse(text, NumberStyles.Float, CultureInfo.InvariantCulture, out var number)
                => JsonValue.Create(number),
            var text => JsonValue.Create(text),
        },
        _ => throw new NotSupportedException(node.GetType().Name),
    };
}
