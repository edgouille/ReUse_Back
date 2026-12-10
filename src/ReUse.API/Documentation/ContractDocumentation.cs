namespace ReUse.API.Documentation;

/// <summary>
/// Sert le contrat écrit à la main (openapi.yaml) et une page de documentation Scalar qui le lit.
/// Le contrat est la seule source de vérité : l'API ne génère pas de document OpenAPI depuis le code.
/// </summary>
public static class ContractDocumentation
{
    private const string ContractFileName = "openapi.yaml";

    /// <summary>
    /// <c>GET /openapi.yaml</c> : le contrat ; <c>GET /docs</c> : la documentation interactive.
    /// </summary>
    public static IEndpointRouteBuilder MapContractDocumentation(this IEndpointRouteBuilder app)
    {
        var contractPath = Path.Combine(AppContext.BaseDirectory, ContractFileName);

        app.MapGet("/openapi.yaml", () => Results.File(contractPath, "application/yaml; charset=utf-8"))
            .ExcludeFromDescription();

        app.MapGet("/docs", () => Results.Content(ScalarPage, "text/html; charset=utf-8"))
            .ExcludeFromDescription();

        return app;
    }

    // Scalar s'installe avec une simple balise <script> ; il lit le contrat servi ci-dessus.
    private const string ScalarPage = """
        <!doctype html>
        <html lang="fr">
          <head>
            <meta charset="utf-8" />
            <meta name="viewport" content="width=device-width, initial-scale=1" />
            <title>API ReUse — documentation</title>
          </head>
          <body>
            <script id="api-reference" data-url="/openapi.yaml"></script>
            <script src="https://cdn.jsdelivr.net/npm/@scalar/api-reference"></script>
          </body>
        </html>
        """;
}
