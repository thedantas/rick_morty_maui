using System.Collections.ObjectModel;
using System.Windows.Input;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using RickMortyApp.Models;
using RickMortyApp.Services;

namespace RickMortyApp.ViewModels;

public partial class CharactersViewModel : ObservableObject
{
    private readonly IRickMortyApiService _apiService;

    [ObservableProperty]
    private ObservableCollection<Character> _characters = new();

    [ObservableProperty]
    private Character? _selectedCharacter;

    [ObservableProperty]
    private string _searchText = string.Empty;

    [ObservableProperty]
    private bool _isBusy;

    [ObservableProperty]
    private string _title = "Characters";

    public ICommand LoadCharactersCommand { get; }
    public ICommand SearchCharactersCommand { get; }
    public ICommand CharacterSelectedCommand { get; }

    public CharactersViewModel(IRickMortyApiService apiService)
    {
        _apiService = apiService;

        LoadCharactersCommand = new AsyncRelayCommand(LoadCharactersAsync);
        SearchCharactersCommand = new AsyncRelayCommand(SearchCharactersAsync);
        CharacterSelectedCommand = new AsyncRelayCommand<Character>(OnCharacterSelectedAsync);
    }

    private async Task LoadCharactersAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            Characters.Clear();
            
            var response = await _apiService.GetCharactersAsync(1);
            
            if (response.Results.Any())
            {
                foreach (var character in response.Results)
                {
                    Characters.Add(character);
                }
            }
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Error", $"Failed to load characters: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task SearchCharactersAsync()
    {
        if (IsBusy || string.IsNullOrWhiteSpace(SearchText)) return;

        try
        {
            IsBusy = true;
            Characters.Clear();
            
            var characters = await _apiService.SearchCharactersAsync(SearchText);
            
            foreach (var character in characters)
            {
                Characters.Add(character);
            }
        }
        catch (Exception ex)
        {
            await Application.Current!.MainPage!.DisplayAlert("Error", $"Failed to search characters: {ex.Message}", "OK");
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task OnCharacterSelectedAsync(Character? character)
    {
        if (character == null) return;

        SelectedCharacter = character;
        
        // Show character details
        await Application.Current!.MainPage!.DisplayAlert("Character", 
            $"Name: {character.Name}\nSpecies: {character.Species}\nStatus: {character.Status}\nGender: {character.Gender}", "OK");
    }
}