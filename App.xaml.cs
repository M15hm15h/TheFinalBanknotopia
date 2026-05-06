using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.Views;

namespace BanknotopiaFirebase
{
    public partial class App : Application
    {
        public static IServiceProvider Services { get; private set; } = null!;
        public User? CurrentUser { get; set; }

        public App(SignInView signInView,
                   IAppUserRepository userRepo, WelcomeView welcomeView,
                   IServiceProvider services)
        {
            InitializeComponent();
            Services = services;
            MainPage = new NavigationPage(welcomeView);

            Task.Run(async () =>
            {
                string? savedUid = await SecureStorage.Default.GetAsync("remembered_uid");
                if (!string.IsNullOrEmpty(savedUid))
                {
                    try
                    {
                        var user = await userRepo.GetUserByIdAsync(savedUid);
                        if (user != null)
                        {
                            CurrentUser = user;
                            MainThread.BeginInvokeOnMainThread(() =>
                            {
                                // FIXED: fresh shell each time
                                var freshShell = services.GetRequiredService<AppShell>();
                                MainPage = freshShell;
                            });
                        }
                    }
                    catch
                    {
                        SecureStorage.Default.Remove("remembered_uid");
                    }
                }
            });
        }
    }
}