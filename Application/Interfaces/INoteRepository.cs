using MCPApp.Domain.Entities;

namespace MCPApp.Application.Interfaces;
public interface INoteRepository
{
    Task<Note> GetNoteByIdAsync(int id);
    Task<IReadOnlyList<Note>> GetAllNotesAsync();
    Task<long> AddNoteAsync(Note note);
}