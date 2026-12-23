using Fitloom.Api.Data;
using Fitloom.Api.Configuration;
using Fitloom.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();
builder.Services.AddProblemDetails();
builder.Services.AddHealthChecks();
builder.Services.AddScoped<IDesignService, DesignService>();
builder.Services.AddScoped<IProductCatalogService, ProductCatalogService>();
builder.Services.AddScoped<IMeasurementProfileService, MeasurementProfileService>();
builder.Services.AddSingleton<IMeasurementCatalogueService, MeasurementCatalogueService>();
builder.Services.AddSingleton<ICaptureReadinessService, CaptureReadinessService>();
builder.Services.AddSingleton<IMeasurementCalculationService, MeasurementCalculationService>();
builder.Services.Configure<ProductImageOptions>(
    builder.Configuration.GetSection(ProductImageOptions.SectionName));
builder.Services.Configure<MeasurementCatalogueOptions>(
    builder.Configuration.GetSection(MeasurementCatalogueOptions.SectionName));
var allowedOrigins = builder.Configuration.GetSection("Cors:AllowedOrigins").Get<string[]>()
    ?? [];
builder.Services.AddCors(options =>
{
    options.AddPolicy("Frontend", policy =>
    {
        if (allowedOrigins.Length > 0)
        {
            policy.WithOrigins(allowedOrigins)
                .AllowAnyHeader()
                .AllowAnyMethod();
        }
    });
});
builder.Services.AddDbContext<FitloomDbContext>(options =>
    options.UseNpgsql(
        builder.Configuration.GetConnectionString("FitloomDb")
        ?? throw new InvalidOperationException(
            "The 'FitloomDb' connection string is not configured. Set it with .NET User Secrets for local development.")));

var app = builder.Build();

app.UseExceptionHandler();

if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseCors("Frontend");
app.MapControllers();
app.MapHealthChecks("/health");

app.Run();

public partial class Program { }
