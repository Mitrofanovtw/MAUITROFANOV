using CommunityToolkit.Mvvm.Input;

namespace MauiApp4;

public partial class MainPage : ContentPage
{
    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    [RelayCommand]
    private async Task OpenContacts()
    {
        await Shell.Current.GoToAsync("//ContactsPage");
    }
}