using BanknotopiaFirebase.Helper;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.Views;
using System.Windows.Input;

namespace BanknotopiaFirebase.ViewModels
{
    public class SignInViewModel : ViewModelBase
    {
        private readonly IAppUserRepository _userRepo;
        private readonly SignUpView _signUpView;
        private readonly AppShell _appShell;

        private string _userName;
        private string _password;
        private bool _entryAsPassword = true;
        private bool _signInMessageVisible = false;
        private string _loginMessage;
        private string _passIcon = FontHelper.OPEN_EYE_ICON;
        private bool _rememberMe;
        private bool _isBusy = false;

        public INavigation Navigation { get; set; }

        public ICommand ShowPasswordCommand { get; }
        public ICommand SignInCommand { get; }
        public ICommand GoToSignUpCommand { get; }

        public SignInViewModel(
            IAppUserRepository userRepo,
            SignUpView signUpView,
            AppShell appShell)
        {
            _userRepo = userRepo;
            _signUpView = signUpView;
            _appShell = appShell;

            ShowPasswordCommand = new Command(TogglePasswordButton);

            SignInCommand = new Command(
                async () => await SignInButtonClickAsync(),
                () => IsSignInButtonEnabled && !IsBusy);

            GoToSignUpCommand = new Command(async () =>
            {
                if (Navigation != null)
                    await Navigation.PushAsync(_signUpView);
            });
        }

        public string UserName
        {
            get => _userName;
            set
            {
                if (_userName != value)
                {
                    _userName = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignInButtonEnabled));
                    RefreshSignInCommand();
                }
            }
        }

        public string UserPassword
        {
            get => _password;
            set
            {
                if (_password != value)
                {
                    _password = value;
                    OnPropertyChanged();
                    OnPropertyChanged(nameof(IsSignInButtonEnabled));
                    RefreshSignInCommand();
                }
            }
        }

        public bool EntryAsPassword
        {
            get => _entryAsPassword;
            set
            {
                if (_entryAsPassword != value)
                {
                    _entryAsPassword = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool SignInMessageVisible
        {
            get => _signInMessageVisible;
            set
            {
                if (_signInMessageVisible != value)
                {
                    _signInMessageVisible = value;
                    OnPropertyChanged();
                }
            }
        }

        public string LoginMessage
        {
            get => _loginMessage;
            set
            {
                if (_loginMessage != value)
                {
                    _loginMessage = value;
                    OnPropertyChanged();
                }
            }
        }

        public string PassIcon
        {
            get => _passIcon;
            set
            {
                if (_passIcon != value)
                {
                    _passIcon = value;
                    OnPropertyChanged();
                }
            }
        }

        public bool RememberMe
        {
            get => _rememberMe;
            set
            {
                if (_rememberMe != value)
                {
                    _rememberMe = value;
                    OnPropertyChanged();
                }
            }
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
                    RefreshSignInCommand();
                }
            }
        }

        public bool IsNotBusy => !_isBusy;

        public bool IsSignInButtonEnabled =>
            !string.IsNullOrEmpty(UserName) &&
            !string.IsNullOrEmpty(UserPassword);

        private void TogglePasswordButton()
        {
            EntryAsPassword = !EntryAsPassword;
            PassIcon = EntryAsPassword
                ? FontHelper.OPEN_EYE_ICON
                : FontHelper.CLOSED_EYE_ICON;
        }

        private async Task SignInButtonClickAsync()
        {
            if (IsBusy) return;

            IsBusy = true;
            SignInMessageVisible = false;

            try
            {
                var user = await _userRepo.SignInAsync(UserName, UserPassword);

                if (user == null)
                    throw new Exception("Invalid username or password");

                if (RememberMe)
                    await SecureStorage.Default.SetAsync("remembered_uid", user.FirebaseId);
                else
                    SecureStorage.Default.Remove("remembered_uid");

                ((App)Application.Current!).CurrentUser = user;

                // FIXED: get a fresh AppShell each login instead of reusing the singleton
                var freshShell = IPlatformApplication.Current!.Services.GetRequiredService<AppShell>();
                Application.Current!.MainPage = freshShell;
            }
            catch (Exception ex)
            {
                SignInMessageVisible = true;
                LoginMessage = ex.Message;
            }
            finally
            {
                IsBusy = false;
            }
        }

        public async Task OnAppearing()
        {
            string? savedEmail = await SecureStorage.Default.GetAsync("current_user_email");
            if (!string.IsNullOrEmpty(savedEmail))
                UserName = savedEmail;
        }

        private void RefreshSignInCommand()
        {
            (SignInCommand as Command)?.ChangeCanExecute();
        }
    }
}