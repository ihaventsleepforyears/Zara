namespace Zara.Api.Models;

public sealed class NoteInput
{
    public int AccountId { get; set; }

    public string? Title { get; set; }

    public string? Content { get; set; }

    public bool IsPinned { get; set; }
}
