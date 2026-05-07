using MCPApp.Domain.Entities;
using MCPApp.Application.Interfaces;

namespace MCPApp.Application.Services;
public sealed class NoteService
{
    private readonly INoteRepository _noteRepository;

    public NoteService(INoteRepository noteRepository)
    {
        _noteRepository = noteRepository;
    }
    public Task<Note> GetNoteByIdAsync(int id)
    {        return _noteRepository.GetNoteByIdAsync(id);
    }
    public Task<IReadOnlyList<Note>> GetAllNotesAsync()
    {
        return _noteRepository.GetAllNotesAsync();
    }
    public Task<long> AddNoteAsync(Note note)
    {
        return _noteRepository.AddNoteAsync(note);
    }
}