using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using ModelContextProtocol.Server;
using System.ComponentModel;

var builder = Host.CreateApplicationBuilder(args);

// MUY IMPORTANTE: Los logs van a stderr, NO a stdout
builder.Logging.ClearProviders();
builder.Logging.AddConsole(options =>
{
    options.LogToStandardErrorThreshold = LogLevel.Trace;
});

builder.Services
    .AddMcpServer()
    .WithStdioServerTransport()
    .WithToolsFromAssembly();

await builder.Build().RunAsync();

[McpServerToolType]
public static class HerramientasSaludo
{
    [McpServerTool, Description("Saluda al usuario por su nombre")]
    public static string Saludar(string nombre)
        => $"¡Hola {nombre}! Saludos desde el corazón de .NET!";
}

