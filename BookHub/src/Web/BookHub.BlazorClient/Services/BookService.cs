using System.Net.Http.Json;
using BookHub.Shared.DTOs;

namespace BookHub.BlazorClient.Services;

public class BookService : IBookService
{
    private readonly HttpClient _httpClient;

    public BookService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<IEnumerable<BookDto>> GetAllBooksAsync()
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<BookDto>>("api/books")
               ?? Enumerable.Empty<BookDto>();
    }

    public async Task<BookDto?> GetBookByIdAsync(Guid id)
    {
        return await _httpClient.GetFromJsonAsync<BookDto>($"api/books/{id}");
    }

    public async Task<IEnumerable<BookDto>> SearchBooksAsync(string searchTerm)
    {
        return await _httpClient.GetFromJsonAsync<IEnumerable<BookDto>>(
                   $"api/books/search?term={searchTerm}"
               ) ?? Enumerable.Empty<BookDto>();
    }
}
