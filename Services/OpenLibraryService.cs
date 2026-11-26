using System.Net.Http.Json;
using System.Text.Json.Serialization;
using MyApp.Models;

namespace MyApp.Services;

// This class talks to the Open Library API and gives us back
// nice and simple Book objects we can use in our pages.
public class OpenLibraryService
{
    private readonly HttpClient _http;

    public OpenLibraryService(HttpClient http)
    {
        _http = http;
    }

    // Searches for books and returns a list of Book objects.
    // The limit controls how many books we pull down.
    // The offset skips the first N results (used for loading more).
    public async Task<List<Book>> SearchBooksAsync(string searchTerm, int limit = 20, int offset = 0)
    {
        // The Open Library search endpoint
        string url = $"https://openlibrary.org/search.json?q={searchTerm}&limit={limit}&offset={offset}";

        // Get the raw response from the API
        var response = await _http.GetFromJsonAsync<SearchResponse>(url);

        // If we got nothing back, just return an empty list
        if (response?.Docs == null)
        {
            return new List<Book>();
        }

        // Turn each raw result into a simple Book object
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

    // Searches for books in a subject/category and returns a list of Book objects.
    // The subject endpoint has a different shape than the search endpoint.
    // The offset skips the first N results (used for loading more).
    public async Task<List<Book>> SearchBySubjectAsync(string subject, int limit = 20, int offset = 0)
    {
        // The Open Library subject endpoint
        string url = $"https://openlibrary.org/subjects/{subject}.json?limit={limit}&offset={offset}";

        // Get the raw response from the API
        var response = await _http.GetFromJsonAsync<SubjectResponse>(url);

        // If we got nothing back, just return an empty list
        if (response?.Works == null)
        {
            return new List<Book>();
        }

        // Turn each raw result into a simple Book object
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

    // Fetches the details of a single work by its id (e.g. "OL82563W").
    // Returns a BookDetail object, or null if the work can't be found.
    public async Task<BookDetail?> GetWorkAsync(string workId)
    {
        // The Open Library work detail endpoint
        string url = $"https://openlibrary.org/works/{workId}.json";

        WorkResponse? response;
        try
        {
            response = await _http.GetFromJsonAsync<WorkResponse>(url);
        }
        catch (HttpRequestException)
        {
            // The work couldn't be loaded (e.g. not found or no connection).
            return null;
        }

        if (response == null)
        {
            return null;
        }

        // The description can be a plain string OR an object with a "value" property.
        string? description = null;
        if (response.Description is string str)
        {
            description = str;
        }
        else if (response.Description is DescriptionObject obj)
        {
            description = obj.Value;
        }

        // Use the first cover id if there is one.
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
            AuthorKeys = response.Authors?.Select(a => a.Author?.Key).Where(k => k != null).Select(k => k!).ToList()
        };
    }
}

// These classes match the JSON that Open Library sends back.
// We only pick out the fields we actually need.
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

// The subject endpoint returns a different shape.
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

// The work detail endpoint returns this shape.
public class WorkResponse
{
    public string? Title { get; set; }

    // The description can be a string OR an object with a "value" property.
    public object? Description { get; set; }

    public List<string>? Subjects { get; set; }

    public List<int>? Covers { get; set; }

    public string? Key { get; set; }

    public List<WorkAuthor>? Authors { get; set; }
}

public class WorkAuthor
{
    public WorkAuthorRef? Author { get; set; }
}

public class WorkAuthorRef
{
    public string? Key { get; set; }
}

// Used when the description is an object like { "type": "/type/text", "value": "..." }.
public class DescriptionObject
{
    public string? Value { get; set; }
}