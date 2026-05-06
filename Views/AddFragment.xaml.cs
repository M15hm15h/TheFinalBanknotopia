using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class AddFragment : ContentPage
{
    public AddFragment(AddViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
    }
}