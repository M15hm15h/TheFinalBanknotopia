using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class ProfileFragment : ContentPage
{
    public ProfileFragment(ProfileViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        var user = ((App)Application.Current!).CurrentUser;
        if (user == null) return; // Guard against null user
        (BindingContext as ProfileViewModel)?.LoadProfile();
    }
}