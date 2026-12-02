using System.Net.Http.Json;
using System.Text.Json.Serialization;
using MyApp.Models;

namespace MyApp.Services;

public class OpenLibraryService
{
    private readonly HttpClient _http;

    public OpenLibraryService(HttpClient http)
    {
        _http = http;
    }

    public async Task<List<Book>> SearchBooksAsync(string searchTerm, int limit = 20, int offset = 0)
    {
        string url = $"https://openlibrary.org/search.json?q={searchTerm}&limit={limit}&offset={offset}";

        var response = await _http.GetFromJsonAsync<SearchResponse>(url);

        if (response?.Docs == null)
        {
            return new List<Book>();
        }


        var books = new List<Book>();
        foreach (var doc in response.Docs)
        {
            var book = new Book
            {
                Title = doc.Title,
                Author = doc.AuthorName?.FirstOrDefault(),
                Year = doc.FirstPublishYear,
                CoverId = doc.CoverI?.ToString(),
                WorkId = doc.Key
            };
            books.Add(book);
        }

        return books;
    }

    public async Task<List<Book>> SearchBySubjectAsync(string subject, int limit = 20, int offset = 0)
    {
        string url = $"https://openlibrary.org/subjects/{subject}.json?limit={limit}&offset={offset}";

        var response = await _http.GetFromJsonAsync<SubjectResponse>(url);

        if (response?.Works == null)
        {
            return new List<Book>();
        }

        var books = new List<Book>();
        foreach (var work in response.Works)
        {
            var book = new Book
            {
                Title = work.Title,
                Author = work.Authors?.FirstOrDefault()?.Name,
                Year = work.FirstPublishYear,
                CoverId = work.CoverId?.ToString(),
                WorkId = work.Key
            };
            books.Add(book);
        }

        return books;
    }

    public async Task<BookDetail?> GetWorkAsync(string workId)
    {
        string url = $"https://openlibrary.org/works/{workId}.json";

        WorkResponse? response;
        try
        {
            response = await _http.GetFromJsonAsync<WorkResponse>(url);
        }
        catch (HttpRequestException)
        {
            return null;
        }

        if (response == null)
        {
            return null;
        }

        string? description = null;
        if (response.Description is string str)
        {
            description = str;
        }
        else if (response.Description is DescriptionObject obj)
        {
            description = obj.Value;
        }

        string? coverId = response.Covers != null && response.Covers.Count > 0
            ? response.Covers[0].ToString()
            : null;

        return new BookDetail
        {
            Title = response.Title,
            Description = description,
            Subjects = response.Subjects,
            CoverId = coverId,
            WorkId = response.Key,
            AuthorKeys = response.Authors?.Select(a => a.Author?.Key).Where(k => k != null).Select(k => k!).ToList(),
            FirstPublishDate = response.FirstPublishDate,
            SubjectPlaces = response.SubjectPlaces,
            SubjectPeople = response.SubjectPeople,
            SubjectTimes = response.SubjectTimes,
            Genres = response.Genres?.Select(g => g.Name).Where(n => n != null).Select(n => n!).ToList(),
            Links = response.Links
        };
    }
}

// JSON response models.
public class SearchResponse
{
    public List<SearchDoc>? Docs { get; set; }
}

public class SearchDoc
{
    public string? Title { get; set; }

    [JsonPropertyName("author_name")]
    public List<string>? AuthorName { get; set; }

    [JsonPropertyName("first_publish_year")]
    public int? FirstPublishYear { get; set; }

    [JsonPropertyName("cover_i")]
    public int? CoverI { get; set; }

    public string? Key { get; set; }
}

public class SubjectResponse
{
    public List<SubjectWork>? Works { get; set; }
}

public class SubjectWork
{
    public string? Title { get; set; }

    [JsonPropertyName("cover_id")]
    public int? CoverId { get; set; }

    [JsonPropertyName("first_publish_year")]
    public int? FirstPublishYear { get; set; }

    public string? Key { get; set; }

    public List<SubjectAuthor>? Authors { get; set; }
}

public class SubjectAuthor
{
    public string? Name { get; set; }
}

public class WorkResponse
{
    public string? Title { get; set; }

    public object? Description { get; set; }

    public List<string>? Subjects { get; set; }

    public List<int>? Covers { get; set; }

    public string? Key { get; set; }

    public List<WorkAuthor>? Authors { get; set; }

    [JsonPropertyName("first_publish_date")]
    public string? FirstPublishDate { get; set; }

    [JsonPropertyName("subject_places")]
    public List<string>? SubjectPlaces { get; set; }

    [JsonPropertyName("subject_people")]
    public List<string>? SubjectPeople { get; set; }

    [JsonPropertyName("subject_times")]
    public List<string>? SubjectTimes { get; set; }

    public List<Genre>? Genres { get; set; }

    public List<WorkLink>? Links { get; set; }
}

public class Genre
{
    public string? Name { get; set; }
}

public class WorkAuthor
{
    public WorkAuthorRef? Author { get; set; }
}

public class WorkAuthorRef
{
    public string? Key { get; set; }
}

public class DescriptionObject
{
    public string? Value { get; set; }
}