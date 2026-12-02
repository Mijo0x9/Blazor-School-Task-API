namespace MyApp.Models;

/* Book Models Details */

public class BookDetail
{
    public string? Title { get; set; }
    public string? Description { get; set; }
    public List<string>? Subjects { get; set; }
    public string? CoverId { get; set; }
    public string? WorkId { get; set; }
    public List<string>? AuthorKeys { get; set; }
    public string? FirstPublishDate { get; set; }
    public List<string>? SubjectPlaces { get; set; }
    public List<string>? SubjectPeople { get; set; }
    public List<string>? SubjectTimes { get; set; }
    public List<string>? Genres { get; set; }
    public List<WorkLink>? Links { get; set; }

    public string? CoverUrl => CoverId == null ? null : $"https://covers.openlibrary.org/b/id/{CoverId}-L.jpg";
}

public class WorkLink
{
    public string? Title { get; set; }
    public string? Url { get; set; }
}