using Microsoft.EntityFrameworkCore;
using MusicLibrary.Infrastructure.Configurations;
using MusicLibrary.Infrastructure.Entities;
using MusicLibrary.Services.Application;
using MusicLibrary.Core.Interfaces;

var builder = WebApplication.CreateBuilder(args);

// Add services following Clean Architecture principles
builder.Services.AddApplicationServices();
builder.Services.AddRepositories();

// Add DbContext and register as IApplicationDbContext
builder.Services.AddDbContext<ArtistDbContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddScoped<IApplicationDbContext>(provider => 
    provider.GetRequiredService<ArtistDbContext>());

// Add Controllers with validation
builder.Services.AddControllers();

// Add API documentation
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new() { Title = "Music Library API", Version = "v1" });
    
    // Include XML comments if available
    var xmlFile = $"{System.Reflection.Assembly.GetExecutingAssembly().GetName().Name}.xml";
    var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
    if (File.Exists(xmlPath))
    {
        c.IncludeXmlComments(xmlPath);
    }
});

var app = builder.Build();

// Ensure database is created
using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<ArtistDbContext>();
    context.Database.EnsureCreated();
}

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(c =>
    {
        c.SwaggerEndpoint("/swagger/v1/swagger.json", "Music Library API V1");
        c.RoutePrefix = string.Empty; // Set Swagger UI at root
    });
    
    app.UseCors(builder =>
    {
        builder.AllowAnyOrigin()
            .AllowAnyMethod()
            .AllowAnyHeader();
    });
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();