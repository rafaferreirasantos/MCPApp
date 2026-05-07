using System.ComponentModel;
using MCPApp.Application.Services;
using ModelContextProtocol.Server;

namespace MCPApp.Tools;

[McpServerToolType]
public sealed class NoteTools(NoteService service)
{
  [McpServerTool(Name = "adicionar_nota")]
  [Description("Adiciona uma nova nota com título e conteúdo.")]

  public async Task<long> AddNoteAsync(string title, string content)
  {
    var note = new Domain.Entities.Note
    {
      Title = title,
      Content = content
    };
    return await service.AddNoteAsync(note);
  }

  [McpServerTool(Name = "listar_notas")]
  [Description("Lista todas as notas existentes.")]
  public async Task<IReadOnlyList<Domain.Entities.Note>> GetAllNotesAsync()
  {
    return await service.GetAllNotesAsync();
  }

  [McpServerTool(Name = "listar_notas_por_id")]
  [Description("Obtém uma nota específica usando seu ID ou código.")]
  public async Task<Domain.Entities.Note> GetNoteByIdAsync(int id)
  {    return await service.GetNoteByIdAsync(id);
  }
}