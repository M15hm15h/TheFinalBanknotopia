using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class WelcomeView : ContentPage
{
    public WelcomeView(WelcomeViewModel vm)
    {
        InitializeComponent();
        BindingContext = vm;
    }
}