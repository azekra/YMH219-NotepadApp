using System.Text.Json;
using YMH219_NotepadApp.Models;

namespace YMH219_NotepadApp.Services;

public sealed class NoteService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private readonly string _filePath;
    private readonly List<Note> _notes = [];

    public NoteService(string? filePath = null)
    {
        _filePath = filePath ?? Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "YMH219-NotepadApp",
            "notes.json");

        LoadNotes();
    }

    public IReadOnlyList<Note> Notes => _notes.AsReadOnly();

    public Exception? LoadError { get; private set; }

    public Note AddNote(string title, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(content);

        var now = DateTime.Now;
        var note = new Note
        {
            Title = title.Trim(),
            Content = content,
            CreatedAt = now,
            UpdatedAt = now
        };

        _notes.Add(note);
        SaveNotes();
        return note;
    }

    public bool UpdateNote(Guid id, string title, string content)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(title);
        ArgumentNullException.ThrowIfNull(content);

        var note = _notes.Find(existingNote => existingNote.Id == id);
        if (note is null)
        {
            return false;
        }

        note.Title = title.Trim();
        note.Content = content;
        note.UpdatedAt = DateTime.Now;
        SaveNotes();
        return true;
    }

    public bool DeleteNote(Guid id)
    {
        var note = _notes.Find(existingNote => existingNote.Id == id);
        if (note is null)
        {
            return false;
        }

        _notes.Remove(note);
        SaveNotes();
        return true;
    }

    public bool ExportToText(Guid id, string filePath)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(filePath);

        var note = _notes.Find(existingNote => existingNote.Id == id);
        if (note is null)
        {
            return false;
        }

        using var writer = new StreamWriter(filePath, false);
        writer.WriteLine(note.Title);
        writer.WriteLine($"Created: {note.CreatedAt:O}");
        writer.WriteLine($"Updated: {note.UpdatedAt:O}");
        writer.WriteLine();
        writer.Write(note.Content);
        return true;
    }

    public void Save()
    {
        SaveNotes();
    }

    private void LoadNotes()
    {
        try
        {
            if (!File.Exists(_filePath))
            {
                return;
            }

            var json = File.ReadAllText(_filePath);
            var loadedNotes = JsonSerializer.Deserialize<List<Note>>(json, JsonOptions);
            if (loadedNotes is not null)
            {
                _notes.AddRange(loadedNotes);
            }
        }
        catch (Exception exception) when (exception is IOException or UnauthorizedAccessException or JsonException)
        {
            LoadError = exception;
            _notes.Clear();
        }
    }

    private void SaveNotes()
    {
        var directory = Path.GetDirectoryName(_filePath);
        if (!string.IsNullOrEmpty(directory))
        {
            Directory.CreateDirectory(directory);
        }

        var json = JsonSerializer.Serialize(_notes, JsonOptions);
        File.WriteAllText(_filePath, json);
    }
}
