using System.Text.Json;
using System.Text.Json.Serialization;
using Microsoft.AspNetCore.Mvc;
using ReUse.API.Documentation;
using ReUse.Application;
using ReUse.Infrastructure;

var builder = WebApplication.CreateBuilder(args);

builder.Services
    .AddApplication()
    .AddInfrastructure(builder.Configuration);

builder.Services
    .AddControllers(options =>
    {
        // Messages de liaison en français (ex. ?pageSize=abc).
        var messages = options.ModelBindingMessageProvider;
        messages.SetAttemptedValueIsInvalidAccessor((value, field) => $"La valeur « {value} » n'est pas valide.");
        messages.SetValueMustBeANumberAccessor(field => "Doit être un nombre.");
        messages.SetValueIsInvalidAccessor(value => $"La valeur « {value} » n'est pas valide.");
    })
    .AddJsonOptions(options =>
        // Les énumérations sortent en texte camelCase, comme dans le contrat (donation, loan, exchange).
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter(JsonNamingPolicy.CamelCase)))
    .ConfigureApiBehaviorOptions(options =>
        // Le contrat répond 422 (et non 400) avec le problème /problems/validation-error.
        options.InvalidModelStateResponseFactory = context =>
        {
            var problem = new ValidationProblemDetails(context.ModelState)
            {
                Type = "/problems/validation-error",
                Title = "Requête invalide",
                Status = StatusCodes.Status422UnprocessableEntity,
                Detail = "Un ou plusieurs champs sont invalides.",
                Instance = context.HttpContext.Request.Path,
            };
            return new UnprocessableEntityObjectResult(problem) { ContentTypes = { "application/problem+json" } };
        });
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();

var app = builder.Build();

app.UseExceptionHandler();
// Les 404 sans corps (route inconnue ou pas encore implémentée) sortent aussi en problem+json.
app.UseStatusCodePages();
app.UseHttpsRedirection();

app.MapControllers();
app.MapHealthChecks("/health");
app.MapContractDocumentation();

app.Run();

// Rend la classe Program visible pour WebApplicationFactory dans ReUse.API.Tests.
public partial class Program;
