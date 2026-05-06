using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.ViewModels;

namespace BanknotopiaFirebase.Views;

public partial class ContactPageView : ContentPage
{
    public ContactPageView(User owner)
    {
        InitializeComponent();
        BindingContext = new ContactViewModel(owner);
    }
}