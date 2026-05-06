using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Collections.ObjectModel;
using System.Windows.Input;
using BanknotopiaFirebase.ViewModels;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.Models;
using BanknotopiaFirebase;

namespace BanknotopiaFirebase.ViewModels
{
    public class HomeViewModel : ViewModelBase
    {
        private readonly IBanknoteRepository _banknoteRepo;
        private List<Banknote> _allBanknotes = new();
        private bool _isBusy;

        public ObservableCollection<Banknote> Banknotes { get; } = new();
        public ObservableCollection<string> CountriesInContinent { get; } = new();

        public string WelcomeMessage =>
            $"Welcome, {(App.Current as App)?.CurrentUser?.FirstName ?? "Collector"}!";
        //public string BanknoteCountMessage =>
        //    $"{Banknotes.Count} banknote{(Banknotes.Count == 1 ? "" : "s")} in your collection";

        public bool IsBusy
        {
            get => _isBusy;
            set { if (_isBusy != value) { _isBusy = value; OnPropertyChanged(); OnPropertyChanged(nameof(IsNotBusy)); } }
        }
        public bool IsNotBusy => !_isBusy;

        // --- Continent selection ---
        private string? _selectedContinent;
        public string? SelectedContinent
        {
            get => _selectedContinent;
            set
            {
                if (_selectedContinent == value) return;
                _selectedContinent = value;
                OnPropertyChanged();
                OnPropertyChanged(nameof(IsEuropeSelected));
                OnPropertyChanged(nameof(IsAsiaSelected));
                OnPropertyChanged(nameof(IsAmericasSelected));
                OnPropertyChanged(nameof(IsAfricaSelected));
                OnPropertyChanged(nameof(IsOceaniaSelected));
                ApplyFilters();
            }
        }

        public bool IsEuropeSelected => SelectedContinent == "Europe";
        public bool IsAsiaSelected => SelectedContinent == "Asia";
        public bool IsAmericasSelected => SelectedContinent == "Americas";
        public bool IsAfricaSelected => SelectedContinent == "Africa";
        public bool IsOceaniaSelected => SelectedContinent == "Oceania";

        // --- Country selection ---
        private string? _selectedCountry;
        public string? SelectedCountry
        {
            get => _selectedCountry;
            set
            {
                if (_selectedCountry == value) return;
                _selectedCountry = value;
                OnPropertyChanged();
                ApplyFilters();
            }
        }

        public bool HasCountries => CountriesInContinent.Count > 0;

        // Commands
        public ICommand SelectContinentCommand { get; }
        public ICommand SelectCountryCommand { get; }
        public ICommand OpenBanknoteCommand { get; }

        private static readonly Dictionary<string, HashSet<string>> ContinentCountries = new()
        {
            ["Europe"] = new() { "France", "Germany", "Italy", "Spain", "United Kingdom", "Netherlands", "Switzerland", "Austria", "Belgium", "Portugal", "Poland", "Sweden", "Norway", "Denmark", "Finland", "Greece", "Czech Republic", "Hungary", "Romania", "Russia", "Ukraine", "Turkey" },
            ["Asia"] = new() { "China", "Japan", "India", "South Korea", "Indonesia", "Thailand", "Vietnam", "Malaysia", "Singapore", "Philippines", "Bangladesh", "Pakistan", "Sri Lanka", "Myanmar", "Cambodia", "Nepal", "Israel", "Saudi Arabia", "UAE", "Iran", "Iraq" },
            ["Americas"] = new() { "USA", "Canada", "Mexico", "Brazil", "Argentina", "Colombia", "Chile", "Peru", "Venezuela", "Cuba", "Jamaica", "Ecuador", "Bolivia", "Paraguay", "Uruguay", "Guatemala", "Honduras", "Panama", "Costa Rica", "Dominican Republic" },
            ["Africa"] = new() { "South Africa", "Nigeria", "Kenya", "Egypt", "Ethiopia", "Ghana", "Tanzania", "Morocco", "Algeria", "Tunisia", "Senegal", "Zimbabwe", "Zambia", "Uganda", "Cameroon", "Ivory Coast", "Mozambique", "Madagascar", "Rwanda", "Botswana" },
            ["Oceania"] = new() { "Australia", "New Zealand", "Papua New Guinea", "Fiji", "Solomon Islands", "Vanuatu", "Samoa", "Tonga", "Kiribati", "Micronesia" },
        };

        public HomeViewModel(IBanknoteRepository banknoteRepo)
        {
            _banknoteRepo = banknoteRepo;

            //OpenBanknoteCommand = new Command<Banknote>(async (banknote) =>
            //{
            //    if (banknote == null) return;
            //    await Shell.Current.Navigation.PushAsync(
            //        new DetailsPageView(banknote, _banknoteRepo));
            //});

            SelectContinentCommand = new Command<string>(continent =>
            {
                SelectedContinent = SelectedContinent == continent ? null : continent;
                SelectedCountry = null;
            });

            SelectCountryCommand = new Command<string>(country =>
            {
                SelectedCountry = SelectedCountry == country ? null : country;
            });
        }

        public async Task LoadBanknotesAsync()
        {
            var currentUser = (App.Current as App)?.CurrentUser;
            if (currentUser == null) return;

            IsBusy = true;
            try
            {
                _allBanknotes = await _banknoteRepo.GetByUserIdAsync(currentUser.FirebaseId);
                ApplyFilters();
                OnPropertyChanged(nameof(WelcomeMessage));
            }
            catch (Exception ex)
            {
                // surface error if you have an alert service, otherwise swallow
                System.Diagnostics.Debug.WriteLine($"LoadBanknotes failed: {ex.Message}");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ApplyFilters()
        {
            Banknotes.Clear();
            CountriesInContinent.Clear();

            IEnumerable<Banknote> filtered = _allBanknotes;

            if (SelectedContinent != null &&
                ContinentCountries.TryGetValue(SelectedContinent, out var continentSet))
            {
                var countries = _allBanknotes
                    .Where(b => continentSet.Contains(b.Country))
                    .Select(b => b.Country)
                    .Distinct()
                    .OrderBy(c => c)
                    .ToList();

                foreach (var c in countries)
                    CountriesInContinent.Add(c);

                filtered = _allBanknotes.Where(b => continentSet.Contains(b.Country));

                if (SelectedCountry != null)
                    filtered = filtered.Where(b => b.Country == SelectedCountry);
            }

            foreach (var b in filtered)
                Banknotes.Add(b);

            //OnPropertyChanged(nameof(BanknoteCountMessage));
            OnPropertyChanged(nameof(HasCountries));
        }
    }
}
