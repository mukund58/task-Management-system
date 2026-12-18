using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using TaskManagement.Data;
using TaskManagement.Features.Auth.Endpoints;
using TaskManagement.Features.Auth;
using TaskManagement.Features.Auth.Entities;
using TaskManagement.Features.Auth.Services;
using TaskManagement.Features.Projects.Endpoints;
using TaskManagement.Features.Projects.Services;
using TaskManagement.Features.Tasks.Endpoints;
using TaskManagement.Features.Tasks.Services;
using TaskManagement.Middleware;

var builder = WebApplication.CreateBuilder(args);
var envFilePath = Path.Combine(builder.Environment.ContentRootPath, ".env");
if (File.Exists(envFilePath))
{
    builder.Configuration.AddInMemoryCollection(DotEnvConfiguration.Read(envFilePath));
}
builder.Configuration.AddEnvironmentVariables();

var connectionString = DatabaseConnectionString.Load(builder.Environment.ContentRootPath);
var jwtSettings = JwtSettings.Load(builder.Configuration);
var redisConnectionString = builder.Configuration["Redis:ConnectionString"];

builder.Services.AddDbContext<AppDbContext>(options => options.UseNpgsql(connectionString));
if (!string.IsNullOrWhiteSpace(redisConnectionString))
{
    builder.Services.AddStackExchangeRedisCache(options =>
    {
        options.Configuration = redisConnectionString;
        options.InstanceName = "task-management:";
    });
}
else if (builder.Environment.IsDevelopment())
{
    builder.Services.AddDistributedMemoryCache();
}
else
{
    throw new InvalidOperationException(
        "Set Redis__ConnectionString in backend/.env or the environment.");
}

builder.Services.AddSingleton(jwtSettings);
builder.Services.AddSingleton<IPasswordHasher<UserAccount>, PasswordHasher<UserAccount>>();
builder.Services.AddScoped<AuthService>();
builder.Services.AddScoped<ProjectListCache>();
builder.Services.AddScoped<ProjectService>();
builder.Services.AddScoped<TaskService>();
builder.Services
    .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.MapInboundClaims = false;
        options.Events = new JwtBearerEvents
        {
            OnMessageReceived = context =>
            {
                context.Token = context.Request.Cookies[AuthCookie.Name];
                return Task.CompletedTask;
            }
        };
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.Key)),
            ValidateIssuer = true,
            ValidIssuer = jwtSettings.Issuer,
            ValidateAudience = true,
            ValidAudience = jwtSettings.Audience,
            ValidateLifetime = true,
            ClockSkew = TimeSpan.FromSeconds(30),
            ValidAlgorithms = [SecurityAlgorithms.HmacSha256]
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddOpenApi();

var app = builder.Build();

if (string.IsNullOrWhiteSpace(redisConnectionString))
{
    app.Logger.LogWarning(
        "Redis__ConnectionString is not set; using process-local memory cache in Development.");
}

app.UseMiddleware<ExceptionMiddleware>();
app.UseAuthentication();
app.UseAuthorization();

if (app.Environment.IsDevelopment())
{
    app.MapOpenApi();
    app.UseSwaggerUI(options =>
    {
        options.SwaggerEndpoint("/openapi/v1.json", "Task Management API v1");
    });
}

app.MapAuthEndpoints();
app.MapProjectEndpoints();
app.MapTaskEndpoints();

await using (var scope = app.Services.CreateAsyncScope())
{
    var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
    await db.Database.MigrateAsync();
}

app.Run();

