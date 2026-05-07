using System.Data;
using Dapper;
using MCPApp.Application.Interfaces;
using MCPApp.Domain.Entities;
using Microsoft.Data.Sqlite;
using Microsoft.Extensions.Logging;

namespace MCPApp.Infrastructure;

file sealed class DateTimeHandler : SqlMapper.TypeHandler<DateTime>
{
  public override void SetValue(IDbDataParameter parameter, DateTime value)
  => parameter.Value = value.ToString("yyyy-MM-dd HH:mm:ss");

  public override DateTime Parse(object value)
  => DateTime.Parse(value.ToString() ?? string.Empty);
}

public class NoteRepository : INoteRepository
{
  private readonly string _connectionString;
  private readonly ILogger<NoteRepository> _logger;
  static NoteRepository()
  {
    SqlMapper.AddTypeHandler(new DateTimeHandler());
  }

  public NoteRepository(string connectionString, ILogger<NoteRepository> logger)
  {   
    _connectionString = connectionString;
    _logger = logger;
    DBInitializaer();
  }

  private void DBInitializaer()
  {
    using var connection = new SqliteConnection(_connectionString);
        connection.Open();
        connection.Execute("""
            CREATE TABLE IF NOT EXISTS Notes (
                Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                Title     VARCHAR(255) NOT NULL,
                Content   TEXT NOT NULL,
                CreatedAt TEXT NOT NULL DEFAULT (datetime('now')),
                UpdatedAt TEXT NOT NULL DEFAULT (datetime('now'))
            )
            """);
  }  
  public async Task<long> AddNoteAsync(Note note)
  {
    if (string.IsNullOrWhiteSpace(note.Title))
      throw new ArgumentException("Note title cannot be empty.");
    if (string.IsNullOrWhiteSpace(note.Content))
      throw new ArgumentException("Note content cannot be empty.");

    await using var connection = new SqliteConnection(_connectionString);
    await connection.ExecuteAsync("""
      INSERT INTO Notes (Title, Content)
      VALUES (@Title, @Content)
    """,
    new { note.Title, note.Content });
    var id = await connection.QuerySingleAsync<long>("SELECT last_insert_rowid()");
    _logger.LogInformation("Added new note with ID {NoteId}", id);
    return id;
  }

  public async Task<IReadOnlyList<Note>> GetAllNotesAsync()
  {
    await using var connection = new SqliteConnection(_connectionString);
    var notes = await connection.QueryAsync<Note>("SELECT Id, Title, Content, CreatedAt, UpdatedAt FROM Notes");
    return notes.AsList();
  }

  public async Task<Note> GetNoteByIdAsync(int id)
  {
    await using var connection = new SqliteConnection(_connectionString);
    var note = await connection.QuerySingleOrDefaultAsync<Note>("""
      SELECT Id, Title, Content, CreatedAt, UpdatedAt
      FROM Notes
      WHERE Id = @Id
    """, new { Id = id });
    if (note == null)
    {
      _logger.LogWarning("Note with ID {NoteId} not found", id);
      throw new KeyNotFoundException($"Note with ID {id} not found.");
    }
    return note;  
  }
}