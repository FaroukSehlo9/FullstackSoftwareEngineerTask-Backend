using System.IdentityModel.Tokens.Jwt;
using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Microsoft.Extensions.Options;
using FullstackSoftwareEngineerTask.API.Extensions;
using FullstackSoftwareEngineerTask.API.Middleware;
using FullstackSoftwareEngineerTask.API.Services;
using FullstackSoftwareEngineerTask.API.Configuration;
using FullstackSoftwareEngineerTask.API.Utilities;
using FullstackSoftwareEngineerTask.Application.Common.SharedResources;
var builder = WebApplication.CreateBuilder(args);
var jwtKey = builder.Configuration["JwtSettings:Key"];
var issuer = builder.Configuration["JwtSettings:Issuer"];
var audience = builder.Configuration["JwtSettings:Audience"];
if (string.IsNullOrWhiteSpace(jwtKey) || Encoding.UTF8.GetByteCount(jwtKey) < 32 || string.IsNullOrWhiteSpace(issuer) || string.IsNullOrWhiteSpace(audience))
    throw new InvalidOperationException("Configure a JWT key of at least 32 bytes, issuer, and audience.");
JwtSettingsValidator.Validate(builder.Configuration);
var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey));
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme).AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
{
    ValidateIssuer = true, ValidIssuer = issuer, ValidateAudience = true, ValidAudience = audience,
    ValidateLifetime = true, ValidateIssuerSigningKey = true, IssuerSigningKey = signingKey,
    ValidAlgorithms = [SecurityAlgorithms.HmacSha256], ClockSkew = TimeSpan.Zero
});
builder.Services.AddAuthorization();
builder.Services.AddControllers(options => options.Filters.AddService<FullstackSoftwareEngineerTask.API.ActionFilter.GeneralResponseFilter>());
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(options =>
{
    options.SwaggerDoc("v1", new OpenApiInfo { Title = "FullstackSoftwareEngineerTask-Backend API", Version = "v1" });
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme { Name = "Authorization", In = ParameterLocation.Header, Type = SecuritySchemeType.Http, Scheme = "bearer", BearerFormat = "JWT" });
    options.AddSecurityRequirement(document => new OpenApiSecurityRequirement { [new OpenApiSecuritySchemeReference("Bearer", document)] = [] });
});
builder.Services.AddLocalization();
builder.Services.AddOptions<RefreshTokenCookieOptions>().Bind(builder.Configuration.GetSection("Auth:Cookie")).ValidateOnStart();
builder.Services.AddSingleton<IValidateOptions<RefreshTokenCookieOptions>, RefreshTokenCookieOptionsValidator>();
builder.Services.AddScoped<RefreshTokenCookieService>();
builder.Services.AddApplicationServices();
builder.Services.AddInfrastructureServices(builder.Configuration);
var app = builder.Build();
app.UseMiddleware<ErrorHandlerMiddleware>();
app.UseMiddleware<SecurityHeadersMiddleware>();
if (app.Environment.IsDevelopment() || app.Configuration.GetValue<bool>("Swagger:Enabled")) { app.UseSwagger(); app.UseSwaggerUI(o => o.SwaggerEndpoint("/swagger/v1/swagger.json", "FullstackSoftwareEngineerTask-Backend API v1")); }
app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
public partial class Program;
