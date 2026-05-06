using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class SearchFragment : ContentPage
{
    private readonly IBanknoteRepository _banknoteRepo;

    public SearchFragment(SearchViewModel vm, IBanknoteRepository banknoteRepo)
    {
        InitializeComponent();
        BindingContext = vm;
        _banknoteRepo = banknoteRepo;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Guard: don't load if no user is logged in
        var user = ((App)Application.Current!).CurrentUser;
        if (user == null) return;

        var vm = BindingContext as SearchViewModel;
        if (vm == null) return;

        try
        {
            await vm.Load();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"SearchFragment.Load failed: {ex.Message}");
        }
    }

    private async void OnDetailsClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.CommandParameter is not Banknote banknote) return;
        await Navigation.PushAsync(new DetailsPageView(banknote, _banknoteRepo));
    }

    private async void OnContactClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.CommandParameter is not Banknote banknote) return;

        var vm = BindingContext as SearchViewModel;
        if (vm == null) return;

        var owner = vm.GetOwner(banknote);
        if (owner != null)
            await Navigation.PushAsync(new ContactPageView(owner));
    }
}