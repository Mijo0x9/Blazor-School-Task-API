namespace MyApp.Models;

// Holds the detailed info about a single book/work.
public class BookDetail
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public List<string>? Subjects { get; set; }
    public string? CoverId { get; set; }
    public string? WorkId { get; set; }
    public List<string>? AuthorKeys { get; set; }

    // Builds the cover image URL from the cover id, or null if there is none.
    public string? CoverUrl => CoverId == null ? null : $"https://covers.openlibrary.org/b/id/{CoverId}-L.jpg";

    // Builds a link to the work's Open Library page.
    public string? OpenLibraryUrl => WorkId == null ? null : $"https://openlibrary.org/works/{WorkId}";
}