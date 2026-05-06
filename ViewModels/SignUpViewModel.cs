using BanknotopiaFirebase.Helper;
using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Input;

namespace BanknotopiaFirebase.ViewModels
{
    public class SignUpViewModel : ViewModelBase
    {
        private readonly IAppUserRepository _userRepo;

        private string _firstName;
        private string _lastName;
        private string _userEmail;
        private string _userMobile;
        private string _userPass;
        private bool _entryAsPassword = true;
        private string _passIcon = FontHelper.OPEN_EYE_ICON;
        private bool _signUpMessageVisible;
        private string _signUpMessage;
        private bool _isBusy = false;

        private string _emailError;
        private string _mobileError;

        public INavigation Navigation { get; set; }
        public ICommand ShowPasswordCommand { get; }
        public ICommand SignUpCommand { get; }
        public ICommand GoToSignInCommand { get; }

        public SignUpViewModel(IAppUserRepository userRepo)
        {
            _userRepo = userRepo;

            ShowPasswordCommand = new Command(TogglePasswordButton);

            SignUpCommand = new Command(
                async () => await SignUpButtonClickAsync(),
                () => IsSignUpButtonEnabled && !IsBusy);

            GoToSignInCommand = new Command(async () =>
            {
                await Navigation.PopAsync();
            });
        }

        public string FirstName
        {
            get => _firstName;
            set
            {
                if (_firstName != value)
                {
                    _firstName = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignUpButtonEnabled));
                    RefreshSignUpCommand();
                }
            }
        }

        public string LastName
        {
            get => _lastName;
            set
            {
                if (_lastName != value)
                {
                    _lastName = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignUpButtonEnabled));
                    RefreshSignUpCommand();
                }
            }
        }

        public string UserEmail
        {
            get => _userEmail;
            set
            {
                if (_userEmail != value)
                {
                    _userEmail = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignUpButtonEnabled));
                    RefreshSignUpCommand();
                }
            }
        }

        public string UserMobile
        {
            get => _userMobile;
            set
            {
                if (_userMobile != value)
                {
                    _userMobile = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignUpButtonEnabled));
                    RefreshSignUpCommand();
                }
            }
        }

        public string UserPass
        {
            get => _userPass;
            set
            {
                if (_userPass != value)
                {
                    _userPass = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignUpButtonEnabled));
                    RefreshSignUpCommand();
                }
            }
        }

        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set { if (_entryAsPassword != value) { _entryAsPassword = value; OnPropertyChanged(); } }
        }

        public string PassIcon
        {
            get => _passIcon;
            set { if (_passIcon != value) { _passIcon = value; OnPropertyChanged(); } }
        }

        public bool SignUpMessageVisible
        {
            get => _signUpMessageVisible;
            set { if (_signUpMessageVisible != value) { _signUpMessageVisible = value; OnPropertyChanged(); } }
        }

        public string SignUpMessage
        {
            get => _signUpMessage;
            set { if (_signUpMessage != value) { _signUpMessage = value; OnPropertyChanged(); } }
        }

        public bool IsBusy
        {
            get => _isBusy;
            set
            {
                if (_isBusy != value)
                {
                    _isBusy = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsNotBusy));
                    RefreshSignUpCommand();
                }
            }
        }

        public bool IsNotBusy => !_isBusy;

        public string EmailError
        {
            get => _emailError;
            set
            {
                if (_emailError != value)
                {
                    _emailError = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(EmailErrorVisible));
                }
            }
        }

        public string MobileError
        {
            get => _mobileError;
            set
            {
                if (_mobileError != value)
                {
                    _mobileError = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(MobileErrorVisible));
                }
            }
        }

        public bool EmailErrorVisible => !string.IsNullOrEmpty(_emailError);
        public bool MobileErrorVisible => !string.IsNullOrEmpty(_mobileError);

        public bool IsSignUpButtonEnabled =>
            !string.IsNullOrEmpty(FirstName) &&
            !string.IsNullOrEmpty(LastName) &&
            !string.IsNullOrEmpty(UserEmail) &&
            !string.IsNullOrEmpty(UserMobile) &&
            !string.IsNullOrEmpty(UserPass);

        private void TogglePasswordButton()
        {
            EntryAsPassword = !EntryAsPassword;
            PassIcon = EntryAsPassword ? FontHelper.CLOSED_EYE_ICON : FontHelper.OPEN_EYE_ICON;
        }

        private bool ValidateInputs()
        {
            bool isValid = true;

            // Email: proper RFC validation via MailAddress
            try
            {
                var trimmed = UserEmail?.Trim() ?? string.Empty;
                var addr = new System.Net.Mail.MailAddress(trimmed);
                if (addr.Address != trimmed)
                    throw new FormatException();
            }
            catch
            {
                EmailError = "Enter a valid email address (e.g. name@gmail.com)";
                isValid = false;
            }

            // Mobile: exactly 10 digits
            var mobile = UserMobile?.Trim() ?? string.Empty;
            if (mobile.Length != 10 || !mobile.All(char.IsDigit))
            {
                MobileError = "Mobile number must be exactly 10 digits";
                isValid = false;
            }

            return isValid;
        }

        private async Task SignUpButtonClickAsync()
        {
            EmailError = null;
            MobileError = null;
            SignUpMessageVisible = false;

            if (!ValidateInputs())
                return;

            IsBusy = true;

            try
            {
                var newUser = new User
                {
                    FirstName = FirstName,
                    LastName = LastName,
                    UserEmail = UserEmail,
                    UserMobile = UserMobile,
                    UserPass = UserPass,
                    RegDate = DateTime.UtcNow
                };

                await _userRepo.CreateAsync(newUser);

                ((App)App.Current!).CurrentUser = newUser;

                var mainPage = IPlatformApplication.Current!.Services.GetService<AppShell>();
                Application.Current!.Windows[0].Page = mainPage;
            }
            catch (Exception ex)
            {
                SignUpMessageVisible = true;
                SignUpMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        private void RefreshSignUpCommand() =>
            (SignUpCommand as Command)?.ChangeCanExecute();
    }
}