using NotesApp.Models;

namespace NotesApp.Services;

public interface INoteService
{
    Task<List<Note>> GetAllAsync();
    Task<Note?> GetByIdAsync(Guid id);
    Task<Note> CreateAsync(Note note);
    Task<bool> UpdateAsync(Guid id, Note note);
    Task<bool> DeleteAsync(Guid id);
}