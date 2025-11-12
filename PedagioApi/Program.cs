using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.DependencyInjection;
using System.Text.Json;

var builder = WebApplication.CreateBuilder(args);

// Ativa o Swagger para testar a API
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen();

var app = builder.Build();

// Habilita Swagger no modo de desenvolvimento
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

// Endpoint simples de teste
app.MapGet("/", () => "🚗 API Pedágio rodando! Use /swagger para testar.");

// Endpoint para receber dados e salvar em arquivo JSON
app.MapPost("/enviar", async (HttpRequest request) =>
{
    try
    {
        using var reader = new StreamReader(request.Body);
        var body = await reader.ReadToEndAsync();

        // Gera nome do arquivo com data e hora
        var timestamp = DateTime.Now.ToString("yyyy-MM-dd_HH-mm");
        var fileName = $"saida_{timestamp}.json";
        var filePath = Path.Combine(AppContext.BaseDirectory, fileName);

        await File.WriteAllTextAsync(filePath, body);

        return Results.Ok(new { mensagem = "Arquivo salvo com sucesso!", arquivo = fileName });
    }
    catch (Exception ex)
    {
        return Results.Problem($"Erro ao salvar o arquivo: {ex.Message}");
    }
});

app.Run();

