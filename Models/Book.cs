namespace MyApp.Models;

/* Book Models Book Main */

public class Book
{
    public string? Title { get; set; }
    public string? Author { get; set; }
    public int? Year { get; set; }
    public string? CoverId { get; set; }
    public string? WorkId { get; set; }

    public string? CoverUrl => CoverId == null ? null : $"https://covers.openlibrary.org/b/id/{CoverId}-M.jpg";
}