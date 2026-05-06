using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using System.Collections.ObjectModel;
using System.Windows.Input;

namespace BanknotopiaFirebase.ViewModels
{
    public class SearchViewModel : ViewModelBase
    {
        private readonly IBanknoteRepository _banknoteRepo;
        private readonly IAppUserRepository _userRepo;
        private List<Banknote> _allBanknotes = new();
        private List<User> _allUsers = new();

        public bool IsAdmin => ((App)Application.Current!).CurrentUser?.IsAdmin == true;

        public List<string> Continents { get; } = new()
        {
            "Europe", "Asia", "Americas", "Africa", "Oceania"
        };

        private static readonly Dictionary<string, List<string>> ContinentCountries = new()
        {
            ["Europe"] = new() { "Albania", "Andorra", "Austria", "Belarus", "Belgium", "Bosnia and Herzegovina", "Bulgaria", "Croatia", "Cyprus", "Czech Republic", "Denmark", "Estonia", "Finland", "France", "Germany", "Greece", "Hungary", "Iceland", "Ireland", "Italy", "Kosovo", "Latvia", "Liechtenstein", "Lithuania", "Luxembourg", "Malta", "Moldova", "Monaco", "Montenegro", "Netherlands", "North Macedonia", "Norway", "Poland", "Portugal", "Romania", "Russia", "San Marino", "Serbia", "Slovakia", "Slovenia", "Spain", "Sweden", "Switzerland", "Ukraine", "United Kingdom", "Vatican City" },
            ["Asia"] = new() { "Afghanistan", "Armenia", "Azerbaijan", "Bahrain", "Bangladesh", "Bhutan", "Brunei", "Cambodia", "China", "East Timor", "Georgia", "India", "Indonesia", "Iran", "Iraq", "Israel", "Japan", "Jordan", "Kazakhstan", "Kuwait", "Kyrgyzstan", "Laos", "Lebanon", "Malaysia", "Maldives", "Mongolia", "Myanmar", "Nepal", "North Korea", "Oman", "Pakistan", "Philippines", "Qatar", "Saudi Arabia", "Singapore", "South Korea", "Sri Lanka", "Syria", "Taiwan", "Tajikistan", "Thailand", "Turkey", "Turkmenistan", "UAE", "Uzbekistan", "Vietnam", "Yemen" },
            ["Americas"] = new() { "Antigua and Barbuda", "Argentina", "Bahamas", "Barbados", "Belize", "Bolivia", "Brazil", "Canada", "Chile", "Colombia", "Costa Rica", "Cuba", "Dominica", "Dominican Republic", "Ecuador", "El Salvador", "Grenada", "Guatemala", "Guyana", "Haiti", "Honduras", "Jamaica", "Mexico", "Nicaragua", "Panama", "Paraguay", "Peru", "Saint Kitts and Nevis", "Saint Lucia", "Saint Vincent", "Suriname", "Trinidad and Tobago", "USA", "Uruguay", "Venezuela" },
            ["Africa"] = new() { "Algeria", "Angola", "Benin", "Botswana", "Burkina Faso", "Burundi", "Cameroon", "Cape Verde", "Central African Republic", "Chad", "Comoros", "Congo", "DR Congo", "Djibouti", "Egypt", "Equatorial Guinea", "Eritrea", "Eswatini", "Ethiopia", "Gabon", "Gambia", "Ghana", "Guinea", "Guinea-Bissau", "Ivory Coast", "Kenya", "Lesotho", "Liberia", "Libya", "Madagascar", "Malawi", "Mali", "Mauritania", "Mauritius", "Morocco", "Mozambique", "Namibia", "Niger", "Nigeria", "Rwanda", "Sao Tome and Principe", "Senegal", "Seychelles", "Sierra Leone", "Somalia", "South Africa", "South Sudan", "Sudan", "Tanzania", "Togo", "Tunisia", "Uganda", "Zambia", "Zimbabwe" },
            ["Oceania"] = new() { "Australia", "Fiji", "Kiribati", "Marshall Islands", "Micronesia", "Nauru", "New Zealand", "Palau", "Papua New Guinea", "Samoa", "Solomon Islands", "Tonga", "Tuvalu", "Vanuatu" }
        };

        public ObservableCollection<string> Countries { get; } = new();
        public ObservableCollection<Banknote> Results { get; } = new();
        public ObservableCollection<string> UserDisplayNames { get; } = new();

        //Admin: user picker 
        private string? _selectedUserDisplayName;
        public string? SelectedUserDisplayName
        {
            get => _selectedUserDisplayName;
            set
            {
                _selectedUserDisplayName = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(ResultsHeader));
                Search();
            }
        }

        private User? SelectedUser =>
            _allUsers.FirstOrDefault(u =>
                $"{u.FirstName} {u.LastName} ({u.UserEmail})" == _selectedUserDisplayName);

        //Continent
        private string? _selectedContinent;
        public string? SelectedContinent
        {
            get => _selectedContinent;
            set
            {
                _selectedContinent = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSelectedContinent));

                SelectedCountry = null;
                Countries.Clear();

                if (_selectedContinent != null && ContinentCountries.TryGetValue(_selectedContinent, out var list))
                    foreach (var c in list)
                        Countries.Add(c);
            }
        }

        public bool HasSelectedContinent => _selectedContinent != null;

        //Country 
        private string? _selectedCountry;
        public string? SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                _selectedCountry = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(HasSelectedCountry));
                OnPropertyChanged(nameof(ResultsHeader));
                Search();
            }
        }

        public bool HasSelectedCountry
        {
            get
            {
                bool hasCountry = !string.IsNullOrEmpty(_selectedCountry);
                bool hasYear = int.TryParse(_yearInput, out int y) && y >= 1000 && y <= 2026;
                bool hasUser = IsAdmin && !string.IsNullOrEmpty(_selectedUserDisplayName);
                return hasCountry || hasYear || hasUser;
            }
        }

        //Year 
        private string? _yearInput;
        public string? YearInput
        {
            get => _yearInput;
            set
            {
                _yearInput = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(YearValidationMessage));
                OnPropertyChanged(nameof(HasYearError));
                OnPropertyChanged(nameof(HasSelectedCountry));
                OnPropertyChanged(nameof(ResultsHeader));
                Search();
            }
        }

        public string YearValidationMessage
        {
            get
            {
                if (string.IsNullOrEmpty(_yearInput)) return string.Empty;
                if (int.TryParse(_yearInput, out int y) && y >= 1000 && y <= 2026) return string.Empty;
                return "Enter a valid year (1000–2026)";
            }
        }

        public bool HasYearError => !string.IsNullOrEmpty(YearValidationMessage);

        public bool ShowNoFilterMessage => !HasSelectedCountry;
        public bool ShowEmptyMessage => HasSelectedCountry && Results.Count == 0;
        public bool HasResults => HasSelectedCountry && Results.Count > 0;

        public bool IsEmpty => ShowEmptyMessage;

        public string ResultsHeader
        {
            get
            {
                bool hasCountry = !string.IsNullOrEmpty(_selectedCountry);
                bool hasYear = int.TryParse(_yearInput, out int y) && y >= 1000 && y <= 2026;
                bool hasUser = IsAdmin && SelectedUser != null;

                var parts = new List<string>();
                if (hasUser) parts.Add($"{SelectedUser!.FirstName} {SelectedUser.LastName}");
                if (hasCountry) parts.Add(_selectedCountry!);
                if (hasYear) parts.Add(y.ToString());

                if (parts.Count == 0) return string.Empty;
                return $"Banknotes · {string.Join(" · ", parts)} ({Results.Count})";
            }
        }


        public ICommand ClearCommand { get; }

        public SearchViewModel(IBanknoteRepository banknoteRepo, IAppUserRepository userRepo)
        {
            _banknoteRepo = banknoteRepo;
            _userRepo = userRepo;

            ClearCommand = new Command(() =>
            {
                SelectedContinent = null;
                SelectedCountry = null;
                YearInput = null;
                SelectedUserDisplayName = null;
                Countries.Clear();
                Results.Clear();
                NotifyStateProperties();
                OnPropertyChanged(nameof(ResultsHeader));
                OnPropertyChanged(nameof(HasSelectedCountry));
            });
        }


        public async Task Load()
        {
            var currentUser = ((App)Application.Current!).CurrentUser;
            if (currentUser == null) return; // Guard

            try
            {
                _allBanknotes = await _banknoteRepo.GetAllAsync();

                if (IsAdmin)
                {
                    _allUsers = _userRepo.GetAllAsync();
                    UserDisplayNames.Clear();
                    foreach (var u in _allUsers.Where(u => u.FirebaseId != currentUser.FirebaseId))
                        UserDisplayNames.Add($"{u.FirstName} {u.LastName} ({u.UserEmail})");
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"SearchViewModel.Load failed: {ex.Message}");
            }
        }

        private void Search()
        {
            Results.Clear();

            var currentUser = ((App)Application.Current!).CurrentUser;
            if (currentUser == null) 
            {
                NotifyStateProperties();
                return;
            }

            bool hasCountry = !string.IsNullOrEmpty(_selectedCountry);
            bool hasYear = int.TryParse(_yearInput, out int year) && year >= 1000 && year <= 2026;
            bool hasUser = IsAdmin && SelectedUser != null;

            if (!hasCountry && !hasYear && !hasUser)
            {
                NotifyStateProperties();
                return;
            }

            var filtered = _allBanknotes.AsEnumerable();

            if (hasUser)
            {
                filtered = filtered.Where(b => b.UserId == SelectedUser!.FirebaseId);
            }
            else
            {
                if (!string.IsNullOrEmpty(currentUser.FirebaseId))
                    filtered = filtered.Where(b => b.UserId != currentUser.FirebaseId);
            }

            if (hasCountry)
                filtered = filtered.Where(b => b.Country == _selectedCountry);

            if (hasYear)
                filtered = filtered.Where(b => b.Year == year);

            foreach (var b in filtered)
                Results.Add(b);

            NotifyStateProperties();
            OnPropertyChanged(nameof(ResultsHeader));
        }

        private void NotifyStateProperties()
        {
            OnPropertyChanged(nameof(ShowNoFilterMessage));
            OnPropertyChanged(nameof(ShowEmptyMessage));
            OnPropertyChanged(nameof(HasResults));
            OnPropertyChanged(nameof(IsEmpty));
        }

        public User? GetOwner(Banknote banknote)
        {
            if (banknote.UserId is null) return null;
            var allUsers = _userRepo.GetAllAsync();
            return allUsers.FirstOrDefault(u => u.FirebaseId == banknote.UserId);
        }
    }
}