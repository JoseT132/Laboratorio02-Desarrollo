using System.Text;
using System.Text.Json.Serialization; 
using Microsoft.EntityFrameworkCore;

using FileDropApi.Data;
using FileDropApi.Repositories;
using FileDropApi.Services;

var builder = WebApplication.CreateBuilder(args);

// ----- Servicios base -----
builder.Services
    .AddControllers()
    .AddJsonOptions(options =>
    {
        options.JsonSerializerOptions.ReferenceHandler = ReferenceHandler.IgnoreCycles;
        options.JsonSerializerOptions.WriteIndented = true;
    });

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// ----- EF Core + SQL Server -----
builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// ----- DI: repos y servicios -----
builder.Services.AddScoped<IMessageRepository, MessageRepository>();
builder.Services.AddScoped<IMessageService, MessageService>();

// ----- CORS (opcional, toma AllowedOrigins de appsettings) -----
var allowedOrigins = builder.Configuration.GetSection("AllowedOrigins").Get<string[]>() ?? Array.Empty<string>();
builder.Services.AddCors(opt =>
{
    opt.AddPolicy("CorsPolicy", p =>
    {
        if (allowedOrigins.Length > 0)
            p.WithOrigins(allowedOrigins).AllowAnyHeader().AllowAnyMethod();
        else
            p.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod();
    });
});

var app = builder.Build();

// ----- Middlewares -----
app.UseCors("CorsPolicy");
app.UseSwagger();
app.UseSwaggerUI();

// ----- Config Storage (para /text) -----
var storage = app.Configuration.GetSection("Storage");
var rootPath = storage["RootPath"] ?? @"\\localhost\textos";
var fileName = storage["FileName"] ?? "mensaje.txt";
var fullPath = Path.Combine(rootPath, fileName);

// ----- Endpoints /text (texto plano) -----
// POST /text: guarda el cuerpo como texto plano
var postText = app.MapPost("/text", async (HttpRequest req) =>
{
    using var reader = new StreamReader(req.Body, Encoding.UTF8);
    var body = await reader.ReadToEndAsync();

    Directory.CreateDirectory(rootPath);
    await File.WriteAllTextAsync(fullPath, body);

    return Results.Ok(new { saved = true, path = fullPath });
});
// Swagger muestre un textarea de text/plain
postText.Accepts<string>("text/plain");

// GET /text: devuelve el contenido del archivo
app.MapGet("/text", async () =>
{
    if (!File.Exists(fullPath))
        return Results.NotFound("No hay texto almacenado.");

    var content = await File.ReadAllTextAsync(fullPath, Encoding.UTF8);
    return Results.Text(content, "text/plain");
});

// ----- Controllers (SQL/N-Capas: /api/...) -----
app.MapControllers();

// Salud
app.MapGet("/", () => "OK");

app.Run();
