using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class UsersListView : ContentPage
{
    private readonly UsersListViewModel _vm;

    public UsersListView(UsersListViewModel vm)
    {
        InitializeComponent();
        _vm = vm;
        BindingContext = vm;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();

        // Guard: don't load if no user is logged in
        var user = ((App)Application.Current!).CurrentUser;
        if (user == null) return;

        try
        {
            await _vm.LoadUsers();
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine($"UsersListView.LoadUsers failed: {ex.Message}");
        }
    }

    private async void OnViewClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.CommandParameter is not User user) return;

        var accountView = IPlatformApplication.Current!.Services.GetService<AccountView>();
        if (accountView == null) return;
        accountView.SetUser(user);
        await Navigation.PushAsync(accountView);
    }

    private async void OnDeleteClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.CommandParameter is not User user) return;

        bool confirm = await DisplayAlert("Delete User",
            $"Delete {user.FirstName} {user.LastName}?", "Yes", "Cancel");
        if (!confirm) return;

        await _vm.DeleteUser(user);
    }

    private async void OnSetAdminClicked(object sender, EventArgs e)
    {
        if (sender is not Button button) return;
        if (button.CommandParameter is not User user) return;

        bool confirm = await DisplayAlert("Set Admin",
            $"Make {user.FirstName} {user.LastName} an admin?", "Yes", "Cancel");
        if (!confirm) return;

        await _vm.MakeAdmin(user);
    }
}