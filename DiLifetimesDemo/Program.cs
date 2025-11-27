using Microsoft.AspNetCore.Builder;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using DiLifetimesDemo.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Register lifetimes
builder.Services.AddTransient<ITransientGuidService, TransientGuidService>();
builder.Services.AddScoped<IScopedGuidService, ScopedGuidService>();
builder.Services.AddSingleton<ISingletonGuidService, SingletonGuidService>();

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Serve simple root that links to swagger
app.MapGet("/", () => Results.Text("<html><body><h2>DiLifetimesDemo Running</h2><p>Go to <a href='/swagger'>/swagger</a></p></body></html>", "text/html"));

app.MapControllers();

Console.WriteLine("DiLifetimesDemo API ready 🚀");

app.Run();
