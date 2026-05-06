using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace BanknotopiaFirebase.ViewModels
{
    public partial class DetailsViewModel : ObservableObject
    {
        private readonly IBanknoteRepository _banknoteRepository;

        [ObservableProperty] private Banknote banknote;
        [ObservableProperty] private bool isEditing;

        [ObservableProperty] private string editName = string.Empty;
        [ObservableProperty] private string editValue = string.Empty;
        [ObservableProperty] private string editYear = string.Empty;

        [ObservableProperty] private ObservableCollection<string> continents = new();
        [ObservableProperty] private ObservableCollection<string> countries = new();
        [ObservableProperty] private string? selectedContinent;
        [ObservableProperty] private string? selectedCountry;

        [ObservableProperty] private ImageSource? frontImageSource;
        [ObservableProperty] private ImageSource? backImageSource;

        private FileResult? _frontFile;
        private FileResult? _backFile;

        public bool IsOwner => ((App)Application.Current!).CurrentUser?.FirebaseId == Banknote?.UserId;
        public bool IsNotEditing => !IsEditing;
        public bool CanEdit => IsOwner && !IsEditing;

        private static readonly Dictionary<string, List<string>> ContinentCountries = new()
        {
            ["Europe"] = new() { "Albania", "Andorra", "Austria", "Belarus", "Belgium", "Bosnia and Herzegovina", "Bulgaria", "Croatia", "Cyprus", "Czech Republic", "Denmark", "Estonia", "Finland", "France", "Germany", "Greece", "Hungary", "Iceland", "Ireland", "Italy", "Kosovo", "Latvia", "Liechtenstein", "Lithuania", "Luxembourg", "Malta", "Moldova", "Monaco", "Montenegro", "Netherlands", "North Macedonia", "Norway", "Poland", "Portugal", "Romania", "Russia", "San Marino", "Serbia", "Slovakia", "Slovenia", "Spain", "Sweden", "Switzerland", "Ukraine", "United Kingdom", "Vatican City" },
            ["Asia"] = new() { "Afghanistan", "Armenia", "Azerbaijan", "Bahrain", "Bangladesh", "Bhutan", "Brunei", "Cambodia", "China", "East Timor", "Georgia", "India", "Indonesia", "Iran", "Iraq", "Israel", "Japan", "Jordan", "Kazakhstan", "Kuwait", "Kyrgyzstan", "Laos", "Lebanon", "Malaysia", "Maldives", "Mongolia", "Myanmar", "Nepal", "North Korea", "Oman", "Pakistan", "Palestine", "Philippines", "Qatar", "Saudi Arabia", "Singapore", "South Korea", "Sri Lanka", "Syria", "Taiwan", "Tajikistan", "Thailand", "Turkey", "Turkmenistan", "UAE", "Uzbekistan", "Vietnam", "Yemen" },
            ["Americas"] = new() { "Antigua and Barbuda", "Argentina", "Bahamas", "Barbados", "Belize", "Bolivia", "Brazil", "Canada", "Chile", "Colombia", "Costa Rica", "Cuba", "Dominica", "Dominican Republic", "Ecuador", "El Salvador", "Grenada", "Guatemala", "Guyana", "Haiti", "Honduras", "Jamaica", "Mexico", "Nicaragua", "Panama", "Paraguay", "Peru", "Saint Kitts and Nevis", "Saint Lucia", "Saint Vincent", "Suriname", "Trinidad and Tobago", "USA", "Uruguay", "Venezuela" },
            ["Africa"] = new() { "Algeria", "Angola", "Benin", "Botswana", "Burkina Faso", "Burundi", "Cameroon", "Cape Verde", "Central African Republic", "Chad", "Comoros", "Congo", "DR Congo", "Djibouti", "Egypt", "Equatorial Guinea", "Eritrea", "Eswatini", "Ethiopia", "Gabon", "Gambia", "Ghana", "Guinea", "Guinea-Bissau", "Ivory Coast", "Kenya", "Lesotho", "Liberia", "Libya", "Madagascar", "Malawi", "Mali", "Mauritania", "Mauritius", "Morocco", "Mozambique", "Namibia", "Niger", "Nigeria", "Rwanda", "Sao Tome and Principe", "Senegal", "Seychelles", "Sierra Leone", "Somalia", "South Africa", "South Sudan", "Sudan", "Tanzania", "Togo", "Tunisia", "Uganda", "Zambia", "Zimbabwe" },
            ["Oceania"] = new() { "Australia", "Fiji", "Kiribati", "Marshall Islands", "Micronesia", "Nauru", "New Zealand", "Palau", "Papua New Guinea", "Samoa", "Solomon Islands", "Tonga", "Tuvalu", "Vanuatu" }
        };

        // FIXED: guard against null Continent as dictionary key
        public DetailsViewModel(Banknote banknote, IBanknoteRepository banknoteRepository)
        {
            _banknoteRepository = banknoteRepository;
            this.banknote = banknote;
            Continents = new ObservableCollection<string>(ContinentCountries.Keys);

            if (!string.IsNullOrEmpty(banknote.Continent) &&
                ContinentCountries.ContainsKey(banknote.Continent))
            {
                SelectedContinent = banknote.Continent;
            }
        }

        partial void OnIsEditingChanged(bool value)
        {
            OnPropertyChanged(nameof(IsNotEditing));
            OnPropertyChanged(nameof(CanEdit));
        }

        // FIXED: guard against null value as dictionary key
        partial void OnSelectedContinentChanged(string? value)
        {
            Countries.Clear();
            SelectedCountry = null;

            if (!string.IsNullOrEmpty(value) &&
                ContinentCountries.TryGetValue(value, out var list))
            {
                foreach (var country in list)
                    Countries.Add(country);
            }
        }

        // FIXED: guard against null Continent and Country
        [RelayCommand]
        private void StartEdit()
        {
            EditName = Banknote.Name ?? string.Empty;
            EditValue = Banknote.Value.ToString();
            EditYear = Banknote.Year.ToString();

            SelectedContinent = !string.IsNullOrEmpty(Banknote.Continent) &&
                                 ContinentCountries.ContainsKey(Banknote.Continent)
                ? Banknote.Continent
                : null;

            SelectedCountry = string.IsNullOrEmpty(Banknote.Country) ? null : Banknote.Country;

            FrontImageSource = !string.IsNullOrEmpty(Banknote.PicUrl1)
                ? ImageSource.FromUri(new Uri(Banknote.PicUrl1))
                : null;

            BackImageSource = !string.IsNullOrEmpty(Banknote.PicUrl2)
                ? ImageSource.FromUri(new Uri(Banknote.PicUrl2))
                : null;

            _frontFile = null;
            _backFile = null;
            IsEditing = true;
        }

        [RelayCommand]
        private void CancelEdit()
        {
            FrontImageSource = null;
            BackImageSource = null;
            _frontFile = null;
            _backFile = null;
            IsEditing = false;
        }

        [RelayCommand]
        private async Task PickFrontImageAsync()
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select front image",
                FileTypes = FilePickerFileType.Images
            });
            if (file == null) return;
            _frontFile = file;
            FrontImageSource = ImageSource.FromFile(file.FullPath);
        }

        [RelayCommand]
        private async Task TakeFrontPhotoAsync()
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await Application.Current!.Windows[0].Page!.DisplayAlert("Error", "Camera permission required.", "OK");
                return;
            }
            if (!MediaPicker.Default.IsCaptureSupported) return;
            var file = await MediaPicker.Default.CapturePhotoAsync();
            if (file == null) return;
            _frontFile = file;
            FrontImageSource = ImageSource.FromFile(file.FullPath);
        }

        [RelayCommand]
        private async Task ChangeFrontPhotoAsync()
        {
            var nav = Application.Current!.Windows[0].Page!;
            string action = await nav.DisplayActionSheet(
                "Front photo", "Cancel", null, "Choose from gallery", "Take photo");

            if (action == "Choose from gallery") await PickFrontImageAsync();
            else if (action == "Take photo") await TakeFrontPhotoAsync();
        }

        [RelayCommand]
        private async Task PickBackImageAsync()
        {
            var file = await FilePicker.Default.PickAsync(new PickOptions
            {
                PickerTitle = "Select back image",
                FileTypes = FilePickerFileType.Images
            });
            if (file == null) return;
            _backFile = file;
            BackImageSource = ImageSource.FromFile(file.FullPath);
        }

        [RelayCommand]
        private async Task TakeBackPhotoAsync()
        {
            var status = await Permissions.RequestAsync<Permissions.Camera>();
            if (status != PermissionStatus.Granted)
            {
                await Application.Current!.Windows[0].Page!.DisplayAlert("Error", "Camera permission required.", "OK");
                return;
            }
            if (!MediaPicker.Default.IsCaptureSupported) return;
            var file = await MediaPicker.Default.CapturePhotoAsync();
            if (file == null) return;
            _backFile = file;
            BackImageSource = ImageSource.FromFile(file.FullPath);
        }

        [RelayCommand]
        private async Task ChangeBackPhotoAsync()
        {
            var nav = Application.Current!.Windows[0].Page!;
            string action = await nav.DisplayActionSheet(
                "Back photo", "Cancel", null, "Choose from gallery", "Take photo");

            if (action == "Choose from gallery") await PickBackImageAsync();
            else if (action == "Take photo") await TakeBackPhotoAsync();
        }

        [RelayCommand]
        private async Task SaveAsync()
        {
            var nav = Application.Current!.Windows[0].Page;
            if (nav == null) return;

            if (string.IsNullOrWhiteSpace(EditName))
            {
                await nav.DisplayAlert("Validation", "Name cannot be empty.", "OK");
                return;
            }

            if (!int.TryParse(EditValue, out int parsedValue) || parsedValue <= 0)
            {
                await nav.DisplayAlert("Validation", "Value must be a positive number.", "OK");
                return;
            }

            if (!int.TryParse(EditYear, out int parsedYear)
                || parsedYear < 1800
                || parsedYear > DateTime.Now.Year)
            {
                await nav.DisplayAlert("Validation", $"Year must be between 1800 and {DateTime.Now.Year}.", "OK");
                return;
            }

            if (SelectedContinent == null)
            {
                await nav.DisplayAlert("Validation", "Please select a continent.", "OK");
                return;
            }

            if (SelectedCountry == null)
            {
                await nav.DisplayAlert("Validation", "Please select a country.", "OK");
                return;
            }

            try
            {
                Banknote.Name = EditName.Trim();
                Banknote.Country = SelectedCountry;
                Banknote.Continent = SelectedContinent;
                Banknote.Value = parsedValue;
                Banknote.Year = parsedYear;

                Stream? frontStream = _frontFile != null ? await _frontFile.OpenReadAsync() : null;
                Stream? backStream = _backFile != null ? await _backFile.OpenReadAsync() : null;

                await _banknoteRepository.UpdateAsync(Banknote, frontStream, backStream);

                frontStream?.Dispose();
                backStream?.Dispose();

                FrontImageSource = null;
                BackImageSource = null;
                _frontFile = null;
                _backFile = null;

                OnPropertyChanged(nameof(Banknote));
                IsEditing = false;
            }
            catch (Exception ex)
            {
                await nav.DisplayAlert("Error", ex.Message, "OK");
            }
        }

        [RelayCommand]
        private async Task DeleteAsync()
        {
            var nav = Application.Current!.Windows[0].Page;
            if (nav == null) return;

            bool confirm = await nav.DisplayAlert(
                "Delete", $"Delete \"{Banknote.Name}\"?", "Yes", "Cancel");
            if (!confirm) return;

            try
            {
                await _banknoteRepository.DeleteAsync(Banknote);
                await Application.Current.Windows[0].Page!.Navigation.PopAsync();
            }
            catch (Exception ex)
            {
                await nav.DisplayAlert("Error", ex.Message, "OK");
            }
        }


    }
}