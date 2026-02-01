using System.Net.Http.Json;
using BookHub.Shared.DTOs;

namespace BookHub.BlazorClient.Services;

public class LoanService : ILoanService
{
    private readonly HttpClient _http;

    public LoanService(HttpClient http)
    {
        _http = http;
    }

    public async Task<IEnumerable<LoanDto>> GetUserLoansAsync(Guid userId)
    {
        return await _http.GetFromJsonAsync<IEnumerable<LoanDto>>(
            $"api/loans/user/{userId}"
        ) ?? Enumerable.Empty<LoanDto>();
    }

    public async Task<IEnumerable<LoanDto>> GetOverdueLoansAsync()
    {
        return await _http.GetFromJsonAsync<IEnumerable<LoanDto>>(
            "api/loans/overdue"
        ) ?? Enumerable.Empty<LoanDto>();
    }

    public async Task<LoanDto> CreateLoanAsync(CreateLoanDto createLoanDto)
    {
        var response = await _http.PostAsJsonAsync("api/loans", createLoanDto);
        response.EnsureSuccessStatusCode();

        return (await response.Content.ReadFromJsonAsync<LoanDto>())!;
    }

    public async Task<LoanDto?> ReturnLoanAsync(Guid loanId)
    {
        var response = await _http.PutAsync($"api/loans/{loanId}/return", null);

        if (!response.IsSuccessStatusCode)
            return null;

        return await response.Content.ReadFromJsonAsync<LoanDto>();
    }
}
