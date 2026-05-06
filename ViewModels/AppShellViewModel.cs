using BanknotopiaFirebase.Views;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.ViewModels
{
    public partial class AppShellViewModel : ObservableObject 
    {
        private bool _isAdmin;
        public bool IsAdmin
        {
            get => _isAdmin;
            set
            {
                SetProperty(ref _isAdmin, value);
                OnPropertyChanged(nameof(IsRegularUser));
            }
        }

        public bool IsRegularUser => !IsAdmin;

        public AppShellViewModel()
        {
            var app = Microsoft.Maui.Controls.Application.Current as App;
            var currentUser = app?.CurrentUser;
            IsAdmin = currentUser?.IsAdmin == true;
        }
    }
}
