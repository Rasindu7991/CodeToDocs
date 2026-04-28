using Scalar.AspNetCore;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddOpenApi();

builder.Services.AddCors(options =>
{
    options.AddDefaultPolicy(policy =>
    {
        policy.WithOrigins("http://localhost:5173")
              .AllowAnyMethod()
              .AllowAnyHeader();
    });
});

builder.Services.AddScoped<CodeToDocs.Application.Interfaces.IGitHubWebhookService, CodeToDocs.Infrastructure.Services.GitHubWebhookService>();
builder.Services.AddScoped<CodeToDocs.Application.Interfaces.ICodeParser, CodeToDocs.Infrastructure.Services.UniversalCodeParser>();
builder.Services.AddScoped<CodeToDocs.Application.Interfaces.IAiService, CodeToDocs.Infrastructure.Services.AzureOpenAiService>();
builder.Services.AddScoped<CodeToDocs.Application.Interfaces.IGitHubClientService, CodeToDocs.Infrastructure.Services.GitHubClientService>();
builder.Services.AddScoped<CodeToDocs.Application.Interfaces.IBillingService, CodeToDocs.Infrastructure.Services.StripeBillingService>();
builder.Services.AddScoped<CodeToDocs.Infrastructure.Services.DocGenerator>();

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.MapScalarApiReference();
}

app.UseCors();
app.UseHttpsRedirection();
app.MapControllers();

var summaries = new[]
{
    "Freezing", "Bracing", "Chilly", "Cool", "Mild", "Warm", "Balmy", "Hot", "Sweltering", "Scorching"
};

app.MapGet("/weatherforecast", () =>
{
    var forecast =  Enumerable.Range(1, 5).Select(index =>
        new WeatherForecast
        (
            DateOnly.FromDateTime(DateTime.Now.AddDays(index)),
            Random.Shared.Next(-20, 55),
            summaries[Random.Shared.Next(summaries.Length)]
        ))
        .ToArray();
    return forecast;
})
.WithName("GetWeatherForecast");

app.Run();

record WeatherForecast(DateOnly Date, int TemperatureC, string? Summary)
{
    public int TemperatureF => 32 + (int)(TemperatureC / 0.5556);
}
