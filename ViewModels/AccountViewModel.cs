using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;

namespace BanknotopiaFirebase.ViewModels
{
    public class AccountViewModel : ViewModelBase
    {
        private readonly IBanknoteRepository _banknoteRepo;
        private User? _user;

        public string FullName => _user != null ? $"{_user.FirstName} {_user.LastName}" : "-";
        public string Email => _user?.UserEmail ?? "-";
        public string Phone => string.IsNullOrWhiteSpace(_user?.UserMobile) ? "Not set" : _user.UserMobile;
        public string MemberSince => _user != null ? $"Member since {_user.RegDate:MMMM yyyy}" : string.Empty;
        public bool IsAdmin => _user?.IsAdmin == true;

        private int _totalBanknotes;
        public int TotalBanknotes
        {
            get => _totalBanknotes;
            set { _totalBanknotes = value; OnPropertyChanged(); OnPropertyChanged(nameof(CollectionSummary)); }
        }

        private int _totalCountries;
        public int TotalCountries
        {
            get => _totalCountries;
            set { _totalCountries = value; OnPropertyChanged(); OnPropertyChanged(nameof(CollectionSummary)); }
        }

        public string CollectionSummary =>
            $"{_totalBanknotes} banknotes from {_totalCountries} countries";

        public AccountViewModel(IBanknoteRepository banknoteRepo)
        {
            _banknoteRepo = banknoteRepo;
        }

        public void SetUser(User user)
        {
            _user = user;
            OnPropertyChanged(nameof(FullName));
            OnPropertyChanged(nameof(Email));
            OnPropertyChanged(nameof(Phone));
            OnPropertyChanged(nameof(MemberSince));
            OnPropertyChanged(nameof(IsAdmin));
        }

        public async Task LoadAsync()
        {
            if (_user?.FirebaseId == null) return;

            var banknotes = await _banknoteRepo.GetByUserIdAsync(_user.FirebaseId);
            TotalBanknotes = banknotes.Count;
            TotalCountries = banknotes.Select(b => b.Country).Distinct().Count();
        }
    }
}
