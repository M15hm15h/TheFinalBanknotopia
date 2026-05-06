using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service;
using BanknotopiaFirebase.Service.DBService;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BanknotopiaFirebase.ViewModels
{
    public partial class AddViewModel : ObservableObject
    {
        private readonly IBanknoteRepository _banknoteRepository;
        private readonly IAppLogger _logger;

        [ObservableProperty] private ImageSource? frontImageSource;
        [ObservableProperty] private ImageSource? backImageSource;
        [ObservableProperty] private bool hasFrontImage;
        [ObservableProperty] private bool hasBackImage;
        [ObservableProperty] private bool isBusy;
        [ObservableProperty] private ObservableCollection<string> continents = new();
        [ObservableProperty] private ObservableCollection<string> countries = new();
        [ObservableProperty] private string? selectedContinent;
        [ObservableProperty] private string? selectedCountry;
        [ObservableProperty] private string? name;
        [ObservableProperty] private string? valueText;
        [ObservableProperty] private string? yearText;

        private FileResult? _frontFile;
        private FileResult? _backFile;

        public bool CanSave =>
            !IsBusy &&
            HasFrontImage &&
            HasBackImage &&
            !string.IsNullOrWhiteSpace(Name) &&
            !string.IsNullOrWhiteSpace(ValueText) &&
            !string.IsNullOrWhiteSpace(YearText) &&
            SelectedContinent != null &&
            SelectedCountry != null;

        private static readonly Dictionary<string, List<string>> ContinentCountries = new()
        {
            ["Europe"] = new() { "Albania", "Andorra", "Austria", "Belarus", "Belgium", "Bosnia and Herzegovina", "Bulgaria", "Croatia", "Cyprus", "Czech Republic", "Denmark", "Estonia", "Finland", "France", "Germany", "Greece", "Hungary", "Iceland", "Ireland", "Italy", "Kosovo", "Latvia", "Liechtenstein", "Lithuania", "Luxembourg", "Malta", "Moldova", "Monaco", "Montenegro", "Netherlands", "North Macedonia", "Norway", "Poland", "Portugal", "Romania", "Russia", "San Marino", "Serbia", "Slovakia", "Slovenia", "Spain", "Sweden", "Switzerland", "Ukraine", "United Kingdom", "Vatican City" },
            ["Asia"] = new() { "Afghanistan", "Armenia", "Azerbaijan", "Bahrain", "Bangladesh", "Bhutan", "Brunei", "Cambodia", "China", "East Timor", "Georgia", "India", "Indonesia", "Iran", "Iraq", "Israel", "Japan", "Jordan", "Kazakhstan", "Kuwait", "Kyrgyzstan", "Laos", "Lebanon", "Malaysia", "Maldives", "Mongolia", "Myanmar", "Nepal", "North Korea", "Oman", "Pakistan", "Palestine", "Philippines", "Qatar", "Saudi Arabia", "Singapore", "South Korea", "Sri Lanka", "Syria", "Taiwan", "Tajikistan", "Thailand", "Turkey", "Turkmenistan", "UAE", "Uzbekistan", "Vietnam", "Yemen" },
            ["Americas"] = new() { "Antigua and Barbuda", "Argentina", "Bahamas", "Barbados", "Belize", "Bolivia", "Brazil", "Canada", "Chile", "Colombia", "Costa Rica", "Cuba", "Dominica", "Dominican Republic", "Ecuador", "El Salvador", "Grenada", "Guatemala", "Guyana", "Haiti", "Honduras", "Jamaica", "Mexico", "Nicaragua", "Panama", "Paraguay", "Peru", "Saint Kitts and Nevis", "Saint Lucia", "Saint Vincent", "Suriname", "Trinidad and Tobago", "USA", "Uruguay", "Venezuela" },
            ["Africa"] = new() { "Algeria", "Angola", "Benin", "Botswana", "Burkina Faso", "Burundi", "Cameroon", "Cape Verde", "Central African Republic", "Chad", "Comoros", "Congo", "DR Congo", "Djibouti", "Egypt", "Equatorial Guinea", "Eritrea", "Eswatini", "Ethiopia", "Gabon", "Gambia", "Ghana", "Guinea", "Guinea-Bissau", "Ivory Coast", "Kenya", "Lesotho", "Liberia", "Libya", "Madagascar", "Malawi", "Mali", "Mauritania", "Mauritius", "Morocco", "Mozambique", "Namibia", "Niger", "Nigeria", "Rwanda", "Sao Tome and Principe", "Senegal", "Seychelles", "Sierra Leone", "Somalia", "South Africa", "South Sudan", "Sudan", "Tanzania", "Togo", "Tunisia", "Uganda", "Zambia", "Zimbabwe" },
            ["Oceania"] = new() { "Australia", "Fiji", "Kiribati", "Marshall Islands", "Micronesia", "Nauru", "New Zealand", "Palau", "Papua New Guinea", "Samoa", "Solomon Islands", "Tonga", "Tuvalu", "Vanuatu" }
        };

        public AddViewModel(IBanknoteRepository banknoteRepository, IAppLogger logger)
        {
            _banknoteRepository = banknoteRepository;
            _logger = logger;
            Continents = new ObservableCollection<string>(ContinentCountries.Keys);
        }

        partial void OnNameChanged(string? value) => OnPropertyChanged(nameof(CanSave));
        partial void OnValueTextChanged(string? value) => OnPropertyChanged(nameof(CanSave));
        partial void OnYearTextChanged(string? value) => OnPropertyChanged(nameof(CanSave));
        partial void OnSelectedCountryChanged(string? value) => OnPropertyChanged(nameof(CanSave));
        partial void OnHasFrontImageChanged(bool value) => OnPropertyChanged(nameof(CanSave));
        partial void OnHasBackImageChanged(bool value) => OnPropertyChanged(nameof(CanSave));
        partial void OnIsBusyChanged(bool value) => OnPropertyChanged(nameof(CanSave));

        partial void OnSelectedContinentChanged(string? value)
        {
            Countries.Clear();
            SelectedCountry = null;
            if (value != null && ContinentCountries.TryGetValue(value, out var list))
                foreach (var country in list)
                    Countries.Add(country);
            OnPropertyChanged(nameof(CanSave));
        }

        [RelayCommand]
        private async Task PickFrontImageAsync()
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "בחר תמונת חזית",
                FileTypes = FilePickerFileType.Images
            });
            if (file == null) return;
            _frontFile = file;
            FrontImageSource = ImageSource.FromFile(file.FullPath);
            HasFrontImage = true;
        }

        [RelayCommand]
        private async Task PickBackImageAsync()
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "בחר תמונת גב",
                FileTypes = FilePickerFileType.Images
            });
            if (file == null) return;
            _backFile = file;
            BackImageSource = ImageSource.FromFile(file.FullPath);
            HasBackImage = true;
        }

        [RelayCommand]
        private async Task TakeFrontPhotoAsync()
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await Shell.Current.DisplayAlert("שגיאה", "נדרשת הרשאת מצלמה", "אישור");
                return;
            }
            if (!MediaPicker.Default.IsCaptureSupported) return;
            var file = await MediaPicker.Default.CapturePhotoAsync();
            if (file == null) return;
            _frontFile = file;
            FrontImageSource = ImageSource.FromFile(file.FullPath);
            HasFrontImage = true;
        }

        [RelayCommand]
        private async Task TakeBackPhotoAsync()
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await Shell.Current.DisplayAlert("שגיאה", "נדרשת הרשאת מצלמה", "אישור");
                return;
            }
            if (!MediaPicker.Default.IsCaptureSupported) return;
            var file = await MediaPicker.Default.CapturePhotoAsync();
            if (file == null) return;
            _backFile = file;
            BackImageSource = ImageSource.FromFile(file.FullPath);
            HasBackImage = true;
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            if (!int.TryParse(ValueText, out int parsedValue) || parsedValue <= 0)
            {
                await Shell.Current.DisplayAlert("שגיאה", "ערך השטר חייב להיות מספר חיובי", "אישור");
                return;
            }
            if (!int.TryParse(YearText, out int parsedYear) || parsedYear < 1800 || parsedYear > DateTime.Now.Year)
            {
                await Shell.Current.DisplayAlert("שגיאה", $"שנה חייבת להיות בין 1800 ל-{DateTime.Now.Year}", "אישור");
                return;
            }

            IsBusy = true;
            try
            {
                var currentUser = (Application.Current as App)!.CurrentUser!;
                var banknote = new Banknote
                {
                    Continent = SelectedContinent,
                    Country = SelectedCountry,
                    Name = Name,
                    Value = parsedValue,
                    Year = parsedYear,
                    UserId = currentUser.FirebaseId
                };

                using var frontStream = await _frontFile!.OpenReadAsync();
                using var backStream = await _backFile!.OpenReadAsync();
                await _banknoteRepository.AddAsync(banknote, frontStream, backStream);

                await Shell.Current.DisplayAlert("הצלחה", "השטר נוסף בהצלחה!", "אישור");
                ResetForm();
                await Shell.Current.GoToAsync("..");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"SaveAsync failed: {ex.Message}");
                await Shell.Current.DisplayAlert("שגיאה", ex.Message, "אישור");
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void ResetForm()
        {
            FrontImageSource = null;
            BackImageSource = null;
            HasFrontImage = false;
            HasBackImage = false;
            _frontFile = null;
            _backFile = null;
            SelectedContinent = null;
            SelectedCountry = null;
            Countries.Clear();
            Name = null;
            ValueText = null;
            YearText = null;
        }
    }
}