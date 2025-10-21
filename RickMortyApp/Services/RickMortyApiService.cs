using System.Text.Json;
using RickMortyApp.Models;

namespace RickMortyApp.Services;

public class RickMortyApiService : IRickMortyApiService
{
    private readonly HttpClient _httpClient;
    private readonly JsonSerializerOptions _jsonOptions;

    public RickMortyApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower
        };
    }

    public async Task<ApiResponse<Character>> GetCharactersAsync(int page = 1)
    {
        try
        {
            var response = await _httpClient.GetStringAsync($"character?page={page}");
            return JsonSerializer.Deserialize<ApiResponse<Character>>(response, _jsonOptions) ?? new ApiResponse<Character>();
        }
        catch (Exception)
        {
            return new ApiResponse<Character>();
        }
    }

    public async Task<Character?> GetCharacterByIdAsync(int id)
    {
        try
        {
            var response = await _httpClient.GetStringAsync($"character/{id}");
            return JsonSerializer.Deserialize<Character>(response, _jsonOptions);
        }
        catch (Exception)
        {
            return null;
        }
    }

    public async Task<List<Character>> SearchCharactersAsync(string searchTerm)
    {
        try
        {
            var response = await _httpClient.GetStringAsync($"character/?name={Uri.EscapeDataString(searchTerm)}");
            var apiResponse = JsonSerializer.Deserialize<ApiResponse<Character>>(response, _jsonOptions);
            return apiResponse?.Results ?? new List<Character>();
        }
        catch (Exception)
        {
            return new List<Character>();
        }
    }
}