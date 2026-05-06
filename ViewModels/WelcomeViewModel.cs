using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BanknotopiaFirebase.Views;

namespace BanknotopiaFirebase.ViewModels
{
    public partial class WelcomeViewModel : ObservableObject
    {
        [RelayCommand]
        private async Task GoToSignIn()
        {
            await Application.Current!.MainPage!.Navigation.PushAsync(
                App.Services.GetRequiredService<SignInView>());
        }


    }
}
