using RickMortyApp.ViewModels;

namespace RickMortyApp;

public partial class MainPage : ContentPage
{
    public MainPage(CharactersViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}