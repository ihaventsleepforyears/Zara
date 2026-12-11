namespace Zara.Api.Models;

public sealed class NoteDto
{
    public int NoteId { get; set; }

    public int AccountId { get; set; }

    public string? Login { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool IsPinned { get; set; }

    public string? TitleWithLogin { get; set; }

    public string? CreatedAtFormatted { get; set; }

    public string? UpdatedAtFormatted { get; set; }

    public int DaysSinceCreated { get; set; }
}
