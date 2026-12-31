using Asp.Versioning;
using ClinicIn.Infrastructure;
using ClinicIn.Infrastructure.Context;
using ClinicIn.Localizations;
using ClinicIn.Middlewares;
using ClinicIn.Services;
using Microsoft.Extensions.Localization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();

builder.Services.AddApiVersioning(options =>
{
    options.DefaultApiVersion = new ApiVersion(1);
    options.AssumeDefaultVersionWhenUnspecified = true;
    options.ReportApiVersions = true;
    options.ApiVersionReader = new UrlSegmentApiVersionReader();
}).AddMvc();

builder.Services.AddSingleton<IStringLocalizer, JsonStringLocalizer>();
builder.Services.AddHttpContextAccessor();

builder.Services
    .AddInfrastructureLayer(builder.Configuration)
    .AddServicesLayer(builder.Configuration);

var app = builder.Build();

app.UseMiddleware<ErrorHandlingMiddleware>();

// Seed data. The database must already be migrated.
using (var scope = app.Services.CreateScope())
    await scope.ServiceProvider.GetRequiredService<SeedDataService>().SeedAsync();

app.UseHttpsRedirection();

var supportedCultures = new[] { "ar", "en", "fr" };
app.UseRequestLocalization(new RequestLocalizationOptions()
    .SetDefaultCulture(supportedCultures[0])
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures));

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();
app.MapGet("/ping", () => Results.Ok($"{DateTime.UtcNow} : App Is Running...."));

app.Run();
