using MCPApp.Application.Interfaces;
using MCPApp.Domain.Entities;
using MCPApp.Application.Services;
using MCPApp.Infrastructure;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;

var builder = Host.CreateApplicationBuilder(args);

// Força o caminho absoluto para o banco para evitar falha de permissão no Claude Desktop
var dbPath = "/Users/rafael/Dev/learning/MCPServer/MCPApp/notes.db";
var connectionString = builder.Configuration.GetConnectionString("NotesDB") ?? $"Data Source={dbPath}";

// Limpa qualquer log de console, pois texto extra quebra a comunicação JSON-RPC no StdOut
builder.Logging.ClearProviders();

builder.Services.AddSingleton<INoteRepository>(sp =>
{
  var logger = sp.GetRequiredService<ILogger<NoteRepository>>();
  return new NoteRepository(connectionString, logger);
});

builder.Services.AddSingleton<NoteService>();
builder.Services
.AddMcpServer()
.WithStdioServerTransport()
.WithToolsFromAssembly();

var app = builder.Build();

// Força a inicialização do repositório (e a criação do banco de dados) no startup
app.Services.GetRequiredService<INoteRepository>();

async Task RunStartupTestAsync(IHost host)
{
    using var scope = host.Services.CreateScope();
    var services = scope.ServiceProvider;
    var logger = services.GetRequiredService<ILoggerFactory>().CreateLogger("Startup");
    var noteService = services.GetRequiredService<NoteService>();

    try
    {
        var notes = await noteService.GetAllNotesAsync();
        if (!notes.Any())
        {
            logger.LogInformation("Nenhuma nota encontrada. Adicionando uma nota de demonstração...");
            var newNoteId = await noteService.AddNoteAsync(new Note { Title = "Nota de Demonstração", Content = "Esta nota foi criada automaticamente durante a inicialização." });
            logger.LogInformation("Nota de demonstração adicionada com sucesso. ID: {NoteId}", newNoteId);
        }
    }
    catch (Exception ex)
    {
        logger.LogError(ex, "Falha ao executar o teste de inicialização para adicionar nota de demonstração.");
    }
}

await RunStartupTestAsync(app);
await app.RunAsync();