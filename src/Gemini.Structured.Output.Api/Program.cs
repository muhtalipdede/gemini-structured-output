using Gemini.Structured.Output.Application.Extensions;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();

// Learn more about configuring Swagger/OpenAPI at https://aka.ms/aspnetcore/swashbuckle
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

// Get Gemini API Key from configuration
var geminiApiKey = builder.Configuration["GeminiApiKey"] ?? 
                   throw new InvalidOperationException("GeminiApiKey is required in configuration");

// Add Application Services
builder.Services.AddApplicationServices(geminiApiKey);

var app = builder.Build();

// Configure the HTTP request pipeline.
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();

app.UseAuthorization();

app.MapControllers();

app.Run();
