using RickMortyApp.Models;

namespace RickMortyApp.Services;

public interface IRickMortyApiService
{
    Task<ApiResponse<Character>> GetCharactersAsync(int page = 1);
    Task<Character?> GetCharacterByIdAsync(int id);
    Task<List<Character>> SearchCharactersAsync(string searchTerm);
}