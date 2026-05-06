using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class AccountView : ContentPage
{
    public AccountView(AccountViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await (BindingContext as AccountViewModel)!.LoadAsync();
    }

    public void SetUser(User user)
    {
        (BindingContext as AccountViewModel)!.SetUser(user);
    }
}