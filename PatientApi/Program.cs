using Microsoft.OpenApi.Models;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(c =>
{
    c.SwaggerDoc("v1", new OpenApiInfo 
    { 
        Title = "Patient Management API", 
        Version = "v1",
        Description = "API para busca de pacientes e telefones com dados mockados (Versão .NET 9.0)."
    });
});

// Register Business Services
builder.Services.AddSingleton<PatientApi.Services.IPatientService, PatientApi.Services.PatientService>();

var app = builder.Build();

// Enable Swagger in ALL environments for easy testing
app.UseSwagger();
app.UseSwaggerUI(c =>
{
    c.SwaggerEndpoint("/swagger/v1/swagger.json", "Patient API v1");
    c.RoutePrefix = string.Empty; // Set Swagger as the home page
});

// Only use HTTPS redirection if not in Development/Sandbox
if (!app.Environment.IsDevelopment())
{
    app.UseHttpsRedirection();
}

app.UseAuthorization();
app.MapControllers();

app.Run();

// Required for Integration Tests in .NET 6+
public partial class Program { }
