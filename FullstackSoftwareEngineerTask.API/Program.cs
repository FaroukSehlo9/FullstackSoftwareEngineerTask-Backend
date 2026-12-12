using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using FullstackSoftwareEngineerTask.API.Extensions;
using FullstackSoftwareEngineerTask.API.Middleware;
using FullstackSoftwareEngineerTask.API.Utilities;
using FullstackSoftwareEngineerTask.API.Serialization;
using FullstackSoftwareEngineerTask.API.OpenApi;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
using FullstackSoftwareEngineerTask.Application.Communications;
using System.Net;
using System.Text.Json.Serialization;
using FullstackSoftwareEngineerTask.Domain.Helpers.CommonEnums;
var builder = WebApplication.CreateBuilder(args);
var jwtKey = builder.Configuration["JwtSettings:Key"];
var issuer = builder.Configuration["JwtSettings:Issuer"];
var audience = builder.Configuration["JwtSettings:Audience"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32 || string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
    throw new InvalidOperationException("Configure a JWT key of at least 32 bytes, issuer, and audience.");
JwtSettingsValidator.Validate(builder.Configuration);
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options =>
{
    options.TokenValidationParameters = new TokenValidationParameters
    {
        ValidateIssuer = true, ValidIssuer = issuer, ValidateAudience = true, ValidAudience = audience,
        ValidateLifetime = true, ValidateIssuerSigningKey = true, IssuerSigningKey = signingKey,
        ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.Zero
    };
    options.Events = new JwtBearerEvents
    {
        OnChallenge = async context =>
        {
            context.HandleResponse();
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            context.Response.ContentType = "application/json; charset=utf-8";
            context.Response.Headers.WWWAuthenticate = "Bearer";
            var messages = context.HttpContext.RequestServices
                .GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizer<GeneralMessages>>();
            await context.Response.WriteAsJsonAsync(
                new GeneralResponse<object>(messages[nameof(GeneralMessages.LoginRequired)], HttpStatusCode.Unauthorized));
        }
    };
});
builder.Services.AddAuthorization(options =>
    options.DefaultPolicy = new Microsoft.AspNetCore.Authorization.AuthorizationPolicyBuilder()
        .RequireAuthenticatedUser().Build());
builder.Services.AddControllers(options => options.Filters.AddService<FullstackSoftwareEngineerTask.API.ActionFilter.GeneralResponseFilter>())
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter<TrackStatus>());
        options.JsonSerializerOptions.Converters.Add(new JsonStringEnumConverter<DistributionStatus>());
        options.JsonSerializerOptions.Converters.Add(new GeneralResponseJsonConverterFactory());
    });
builder.Services.Configure<Microsoft.AspNetCore.Mvc.ApiBehaviorOptions>(options =>
{
    options.InvalidModelStateResponseFactory = context =>
    {
        var messages = context.HttpContext.RequestServices
            .GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizer<GeneralMessages>>();
        var response = new GeneralResponse<object>(messages[GeneralMessages.InvalidRequest], HttpStatusCode.BadRequest);
        return new Microsoft.AspNetCore.Mvc.BadRequestObjectResult(response);
    };
});
builder.Services.AddEndpointsApiExplorer();
if (builder.Environment.IsDevelopment() || builder.Environment.IsEnvironment("Testing"))
    builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "FullstackSoftwareEngineerTask-Backend API", Version = "v1" });
    options.SchemaFilter<DescriptionAttributeSchemaFilter>();
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Name = "Authorization", In = ParameterLocation.Header, Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", document)] = [] });
});
var corsOrigins = (builder.Configuration["App:CorsOrigins"] ?? string.Empty)
    .Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries);
builder.Services.AddCors(options => options.AddPolicy("Frontend", policy => policy
    .WithOrigins(corsOrigins).AllowAnyHeader().AllowAnyMethod()));
builder.Services.AddLocalization();
var supportedCultures = new[] { "en", "ar" };
var localizationOptions = new RequestLocalizationOptions()
    .SetDefaultCulture("en-US")
    .AddSupportedCultures(supportedCultures)
    .AddSupportedUICultures(supportedCultures);
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
var app = builder.Build();
app.UseRequestLocalization(localizationOptions);
if (!app.Environment.IsEnvironment("Testing"))
{
    await using var scope = app.Services.CreateAsyncScope();
    try
    {
        var seedCounts = await scope.ServiceProvider.GetRequiredService<FullstackSoftwareEngineerTask.Infrastructure.Seeding.DatabaseSeeder>().SeedAsync();
        app.Logger.LogInformation("Database seeding complete: {Artists} artists, {Tracks} tracks, {Dsps} DSPs, {Distributions} distributions inserted.", seedCounts.Artists, seedCounts.Tracks, seedCounts.Dsps, seedCounts.Distributions);
    }
    catch (Exception exception)
    {
        app.Logger.LogWarning(exception, "Database seeding was skipped. Apply the EF Core migrations and restart the API to seed artists.");
    }
}
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
app.UseStatusCodePages(async statusContext =>
{
    if (statusContext.HttpContext.Response.StatusCode != StatusCodes.Status404NotFound)
        return;
    var messages = statusContext.HttpContext.RequestServices
        .GetRequiredService<Microsoft.Extensions.Localization.IStringLocalizer<GeneralMessages>>();
    statusContext.HttpContext.Response.ContentType = "application/json; charset=utf-8";
    await statusContext.HttpContext.Response.WriteAsJsonAsync(
        new GeneralResponse<object>(messages[GeneralMessages.RouteNotFound], HttpStatusCode.NotFound));
});
app.UseRouting();
app.UseCors("Frontend");
if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Testing")) { app.UseSwagger(); app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "FullstackSoftwareEngineerTask-Backend API v1")); }
if (!app.Environment.IsEnvironment("Testing"))
    app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
public partial class Program;

