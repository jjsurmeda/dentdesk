using System.Text.Json.Serialization;
using DentDesk.Api.Assessment;
using DentDesk.Api.Contracts;

var builder = WebApplication.CreateBuilder(args);
builder.Services.ConfigureHttpJsonOptions(options => options.SerializerOptions.Converters.Add(new JsonStringEnumConverter()));
foreach (var kind in Enum.GetValues<Assessor>())
    builder.Services.AddSingleton<IAssessor>(new RuleAssessor(kind));
builder.Services.AddSingleton<AssessmentService>();
var app = builder.Build();

app.MapGet("/health", () => Results.Ok(new { status = "ok" }));
app.MapPost("/api/assessments", async (ClaimFile claim, AssessmentService service, CancellationToken cancellationToken) =>
{
    try
    {
        return Results.Ok(await service.AssessAsync(claim, cancellationToken));
    }
    catch (ArgumentException exception)
    {
        return Results.BadRequest(new { error = exception.Message });
    }
});

app.Run();
