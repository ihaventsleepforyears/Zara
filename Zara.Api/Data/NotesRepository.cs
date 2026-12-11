using Microsoft.Data.SqlClient;
using Zara.Api.Models;

namespace Zara.Api.Data;

public sealed class NotesRepository
{
    private const string SelectAllSql = """
        SELECT NoteID, AccountID, Login, Title, Content, IsPinned,
               TitleWithLogin, CreatedAtFormatted, UpdatedAtFormatted, DaysSinceCreated
        FROM dbo.vw_Notes
        WHERE (@search IS NULL
               OR Title LIKE N'%' + @search + N'%'
               OR Content LIKE N'%' + @search + N'%'
               OR Login LIKE N'%' + @search + N'%')
        ORDER BY IsPinned DESC, NoteID;
        """;

    private const string SelectByIdSql = """
        SELECT NoteID, AccountID, Login, Title, Content, IsPinned,
               TitleWithLogin, CreatedAtFormatted, UpdatedAtFormatted, DaysSinceCreated
        FROM dbo.vw_Notes
        WHERE NoteID = @id;
        """;

    private readonly string _connectionString;

    public NotesRepository(IConfiguration configuration)
    {
        _connectionString = configuration.GetConnectionString("BeautySalonDB")
            ?? throw new InvalidOperationException(
                "В appsettings.json не задана строка подключения BeautySalonDB.");
    }

    public List<NoteDto> GetAll(string? search)
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new SqlCommand(SelectAllSql, connection);
        command.Parameters.AddWithValue("@search",
            string.IsNullOrWhiteSpace(search) ? (object)DBNull.Value : search.Trim());

        using SqlDataReader reader = command.ExecuteReader();
        List<NoteDto> notes = new List<NoteDto>();
        while (reader.Read())
        {
            notes.Add(Map(reader));
        }

        return notes;
    }

    public NoteDto? GetById(int id)
    {
        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new SqlCommand(SelectByIdSql, connection);
        command.Parameters.AddWithValue("@id", id);

        using SqlDataReader reader = command.ExecuteReader();
        return reader.Read() ? Map(reader) : null;
    }

    public int Create(NoteInput input)
    {
        const string sql = """
            INSERT INTO dbo.Notes (AccountID, Title, Content, IsPinned)
            OUTPUT INSERTED.NoteID
            VALUES (@accountId, @title, @content, @isPinned);
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@accountId", input.AccountId);
        command.Parameters.AddWithValue("@title", (input.Title ?? string.Empty).Trim());
        command.Parameters.AddWithValue("@content", (input.Content ?? string.Empty).Trim());
        command.Parameters.AddWithValue("@isPinned", input.IsPinned);

        return Convert.ToInt32(command.ExecuteScalar());
    }

    public int Update(int id, NoteInput input)
    {
        const string sql = """
            UPDATE dbo.Notes
            SET Title = @title,
                Content = @content,
                IsPinned = @isPinned,
                UpdatedAt = SYSDATETIME()
            WHERE NoteID = @id;
            """;

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        command.Parameters.AddWithValue("@title", (input.Title ?? string.Empty).Trim());
        command.Parameters.AddWithValue("@content", (input.Content ?? string.Empty).Trim());
        command.Parameters.AddWithValue("@isPinned", input.IsPinned);

        return command.ExecuteNonQuery();
    }

    public int Delete(int id)
    {
        const string sql = "DELETE FROM dbo.Notes WHERE NoteID = @id;";

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", id);
        return command.ExecuteNonQuery();
    }

    public int Import(IEnumerable<NoteInput> notes)
    {
        const string sql = """
            INSERT INTO dbo.Notes (AccountID, Title, Content, IsPinned)
            VALUES (@accountId, @title, @content, @isPinned);
            """;

        using SqlConnection connection = OpenConnection();
        using SqlTransaction transaction = connection.BeginTransaction();

        int imported = 0;
        try
        {
            foreach (NoteInput note in notes)
            {
                using SqlCommand command = new SqlCommand(sql, connection, transaction);
                command.Parameters.AddWithValue("@accountId", note.AccountId);
                command.Parameters.AddWithValue("@title", (note.Title ?? string.Empty).Trim());
                command.Parameters.AddWithValue("@content", (note.Content ?? string.Empty).Trim());
                command.Parameters.AddWithValue("@isPinned", note.IsPinned);
                imported += command.ExecuteNonQuery();
            }

            transaction.Commit();
        }
        catch
        {
            transaction.Rollback();
            throw;
        }

        return imported;
    }

    public bool AccountExists(int accountId)
    {
        const string sql = "SELECT COUNT(*) FROM dbo.Accounts WHERE AccountID = @id;";

        using SqlConnection connection = OpenConnection();
        using SqlCommand command = new SqlCommand(sql, connection);
        command.Parameters.AddWithValue("@id", accountId);
        return Convert.ToInt32(command.ExecuteScalar()) > 0;
    }

    private SqlConnection OpenConnection()
    {
        SqlConnection connection = new SqlConnection(_connectionString);
        connection.Open();
        return connection;
    }

    private static NoteDto Map(SqlDataReader reader)
    {
        return new NoteDto
        {
            NoteId = reader.GetInt32(0),
            AccountId = reader.GetInt32(1),
            Login = reader.IsDBNull(2) ? null : reader.GetString(2),
            Title = reader.GetString(3),
            Content = reader.GetString(4),
            IsPinned = reader.GetBoolean(5),
            TitleWithLogin = reader.IsDBNull(6) ? null : reader.GetString(6),
            CreatedAtFormatted = reader.IsDBNull(7) ? null : reader.GetString(7),
            UpdatedAtFormatted = reader.IsDBNull(8) ? null : reader.GetString(8),
            DaysSinceCreated = reader.GetInt32(9)
        };
    }
}
