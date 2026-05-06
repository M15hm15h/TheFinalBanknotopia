using BanknotopiaFirebase.ViewModels;
using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;

namespace BanknotopiaFirebase.Views;

public partial class HomeFragment : ContentPage
{
    private readonly IBanknoteRepository _banknoteRepo;

    public HomeFragment(HomeViewModel vm, IBanknoteRepository banknoteRepo)
    {
        InitializeComponent();
        BindingContext = vm;
        _banknoteRepo = banknoteRepo;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        var user = ((App)Application.Current!).CurrentUser;
        if (user == null) return; // Guard
        if (BindingContext is HomeViewModel vm)
            await vm.LoadBanknotesAsync();
    }

    private async void OnDetailsClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.CommandParameter is not Banknote banknote) return;
        await Navigation.PushAsync(new DetailsPageView(banknote, _banknoteRepo));
    }
}