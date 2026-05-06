using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.Views;
using System.Windows.Input;

namespace BanknotopiaFirebase.ViewModels
{
    public class ProfileViewModel : ViewModelBase
    {
        private readonly IBanknoteRepository _banknoteRepo;
        private User? _currentUser;

        public ICommand LogoutCommand { get; }
        public ICommand GoToUsersListCommand { get; }

        public string FullName => _currentUser != null
            ? $"{_currentUser.FirstName} {_currentUser.LastName}"
            : "Unknown";
        public string Email => _currentUser?.UserEmail ?? "-";
        public string Phone => string.IsNullOrWhiteSpace(_currentUser?.UserMobile)
            ? "Not set"
            : _currentUser.UserMobile;
        public string MemberSince => _currentUser != null
            ? $"Member since {_currentUser.RegDate:MMMM yyyy}"
            : string.Empty;
        public bool IsAdmin => _currentUser?.IsAdmin == true;

        private int _totalBanknotes;
        private int _totalCountries;
        public string CollectionSummary =>
            $"You have {_totalBanknotes} banknotes in your collection from {_totalCountries} countries";

        public ProfileViewModel(IBanknoteRepository banknoteRepo)
        {
            _banknoteRepo = banknoteRepo;

            LogoutCommand = new Command(async () =>
            {
                // Get a valid page for alert
                var page = Application.Current?.MainPage;
                if (page == null)
                    return;

                bool confirm = await page.DisplayAlert(
                    "Log Out", "Are you sure you want to log out?", "Yes", "Cancel");

                if (!confirm)
                    return;

                try
                {
                    // Clear user data
                    SecureStorage.Default.Remove("remembered_uid");
                    ((App)App.Current!).CurrentUser = null;

                    // Resolve SignInView safely
                    var services = IPlatformApplication.Current?.Services
                                   ?? Application.Current?.Handler?.MauiContext?.Services;

                    if (services == null)
                        return;

                    var signInPage = services.GetService<SignInView>();
                    if (signInPage == null)
                        return;

                    // 🔥 THE FIX: Reset app completely (NO Shell navigation!)
                    Application.Current!.MainPage = new NavigationPage(signInPage);
                }
                catch (Exception ex)
                {
                    System.Diagnostics.Debug.WriteLine($"Logout failed: {ex.Message}");
                }
            });

            GoToUsersListCommand = new Command(async () =>
            {
                var usersListView = IPlatformApplication.Current!.Services.GetService<UsersListView>();
                await Shell.Current.Navigation.PushAsync(usersListView);
            });
        }

        public async void LoadProfile()
        {
            try
            {
                _currentUser = ((App)App.Current!).CurrentUser;
                if (_currentUser == null) return; // Guard

                OnPropertyChanged(nameof(FullName));
                OnPropertyChanged(nameof(Email));
                OnPropertyChanged(nameof(Phone));
                OnPropertyChanged(nameof(MemberSince));
                OnPropertyChanged(nameof(IsAdmin));

                if (_currentUser.FirebaseId != null)
                {
                    var banknotes = await _banknoteRepo.GetByUserIdAsync(_currentUser.FirebaseId);
                    _totalBanknotes = banknotes?.Count ?? 0;
                    _totalCountries = banknotes?.Select(b => b.Country)
                                                .Where(c => c != null)
                                                .Distinct()
                                                .Count() ?? 0;
                    OnPropertyChanged(nameof(CollectionSummary));
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadProfile failed: {ex.Message}");
            }
        }
    }
}