namespace MyApp.Models;

// A simple class to hold the book info we get from the API
public class Book
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public int? Year { get; set; }
    public string? CoverId { get; set; }
    public string? WorkId { get; set; }

    // Builds the cover image URL from the cover id, or null if there is none.
    public string? CoverUrl => CoverId == null ? null : $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg";
}