using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class SignInView : ContentPage
{
    public SignInView(SignInViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        vm.Navigation = Navigation;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is SignInViewModel vm)
            await vm.OnAppearing();
    }
}