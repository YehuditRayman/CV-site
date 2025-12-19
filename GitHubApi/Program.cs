using GitHubApi.Services;
using GitHubService.Interfaces;
using GitHubService.Models;
using GitHubService.Services;
using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// --- 1. הגדרות (Configuration & Secrets) ---
// שורה זו מחברת בין ה-JSON ב-Secrets למחלקת ה-GitHubSettings
builder.Services.Configure<GitHubSettings>(builder.Configuration.GetSection("GitHubSettings"));

// --- 2. רישום שירותים (Dependency Injection) ---
builder.Services.AddMemoryCache();

// שימוש ב-Scrutor לרישום ה-Service יחד עם ה-Decorator של ה-Cache
builder.Services.AddScoped<IGitHubService, GitHubServiceImplementation>();
builder.Services.Decorate<IGitHubService, CachedGitHubService>();

// --- 3. הגדרות API ו-Swagger ---
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo { Title = "GitHub Portfolio API", Version = "v1" });
});

var app = builder.Build();

// --- 4. הגדרות Middleware (צינור הבקשות) ---
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "GitHub Portfolio API v1"));
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();