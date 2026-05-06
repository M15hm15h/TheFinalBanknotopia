using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class SignUpView : ContentPage
{
    public SignUpView(SignUpViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
        vm.Navigation = Navigation;
    }
}