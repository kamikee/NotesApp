using NotesApp.Models;
using NotesApp.Repositories;

namespace NotesApp.Services;

public class NoteService : INoteService
{
    private readonly INoteRepository _repository;

    public NoteService(INoteRepository repository)
    {
        _repository = repository;
    }

    public Task<List<Note>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Note?> GetByIdAsync(Guid id) => _repository.GetByIdAsync(id);

    public async Task<Note> CreateAsync(Note note)
    {
        if (string.IsNullOrWhiteSpace(note.Title))
            throw new ArgumentException("Заголовок обязателен");
        await _repository.AddAsync(note);
        return note;
    }

    public async Task<bool> UpdateAsync(Guid id, Note note)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;
        note.Id = id;
        await _repository.UpdateAsync(note);
        return true;
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        var existing = await _repository.GetByIdAsync(id);
        if (existing == null) return false;
        await _repository.DeleteAsync(id);
        return true;
    }
}