using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using System.Collections.ObjectModel;

namespace BanknotopiaFirebase.ViewModels
{
    public class UsersListViewModel : ViewModelBase
    {
        private readonly IAppUserRepository _userRepo;
        private List<User> _allUsers = new();

        public ObservableCollection<User> Users { get; } = new();

        private bool _isBusy;
        public bool IsBusy
        {
            get => _isBusy;
            set { _isBusy = value; OnPropertyChanged(); }
        }

        private string? _searchText;
        public string? SearchText
        {
            get => _searchText;
            set
            {
                _searchText = value;
                OnPropertyChanged();
                FilterUsers();
            }
        }

        public bool HasUsers => Users.Count > 0;
        public bool IsEmpty => !IsBusy && Users.Count == 0;

        public UsersListViewModel(IAppUserRepository userRepo)
        {
            _userRepo = userRepo;
        }

        public async Task LoadUsers()
        {
            // Guard: don't load if no user is logged in
            var currentUser = ((App)Application.Current!).CurrentUser;
            if (currentUser == null) return;

            IsBusy = true;
            try
            {
                _allUsers = _userRepo.GetAllAsync();
                FilterUsers();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"LoadUsers failed: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task DeleteUser(User user)
        {
            if (((App)Application.Current!).CurrentUser == null) return;
            await _userRepo.DeleteAsync(user);
            await LoadUsers();
        }

        public async Task MakeAdmin(User user)
        {
            if (user.FirebaseId == null) return;
            if (((App)Application.Current!).CurrentUser == null) return;
            await _userRepo.SetToAdmin(user.FirebaseId);
            await LoadUsers();
        }

        private void FilterUsers()
        {
            Users.Clear();

            // Guard: don't filter if no user is logged in
            var currentUserId = ((App)Application.Current!).CurrentUser?.FirebaseId;
            if (currentUserId == null) return;

            var filtered = _allUsers.Where(u => u.FirebaseId != currentUserId);

            if (!string.IsNullOrWhiteSpace(_searchText))
                filtered = filtered.Where(u =>
                    (u.FirstName?.Contains(_searchText, StringComparison.OrdinalIgnoreCase) == true) ||
                    (u.LastName?.Contains(_searchText, StringComparison.OrdinalIgnoreCase) == true) ||
                    (u.UserEmail?.Contains(_searchText, StringComparison.OrdinalIgnoreCase) == true));

            foreach (var u in filtered)
                Users.Add(u);

            OnPropertyChanged(nameof(HasUsers));
            OnPropertyChanged(nameof(IsEmpty));
        }
    }
}