using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class DetailsPageView : ContentPage
{
    public DetailsPageView(Banknote banknote, IBanknoteRepository banknoteRepository)
    {
        InitializeComponent();
        BindingContext = new DetailsViewModel(banknote, banknoteRepository);
    }
}