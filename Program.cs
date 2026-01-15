using Api.Authentication.Extensions;
using Backend.Extensions;
using System.Text.Json.Serialization;

var builder = WebApplication.CreateBuilder(args);

// Enforce PascalCase in JSON serialization
builder.Services.Configure<Microsoft.AspNetCore.Http.Json.JsonOptions>(options =>
{
    options.SerializerOptions.PropertyNamingPolicy = null;
});

// ✅ ADD CORS SERVICE
builder.Services.AddCors(options =>
{
    options.AddPolicy("AllowReactApp", policy =>
    {
        policy.WithOrigins("http://localhost:3000")
              .AllowAnyHeader()
              .AllowAnyMethod();
    });
});

builder.RegisterBeforeAppDependencies();

// Build the app
var app = builder.Build();

// ✅ USE CORS (IMPORTANT: before Authorization)
app.UseCors("AllowReactApp");

app.RegisterAfterAppDependencies();

/* 
 * When need to enable middleware from Authentication package 
 * comment app.Run(); and uncomment app.RunApplication();
 */

// Start the app
app.Run();
//app.RunApplication();
