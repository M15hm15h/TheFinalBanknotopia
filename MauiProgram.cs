using BanknotopiaApp.Service.DBService;
using BanknotopiaFirebase.Service;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.Service.DBService.Firebase;
using BanknotopiaFirebase.Service.Firebase;
using BanknotopiaFirebase.ViewModels;
using BanknotopiaFirebase.Views;
using CommunityToolkit.Maui;

using Microsoft.Extensions.Logging;
using Syncfusion.Maui.Toolkit.Hosting;

namespace BanknotopiaFirebase
{
    public static class MauiProgram
    {
        public static MauiApp CreateMauiApp()
        {
            var builder = MauiApp.CreateBuilder();
            builder
                .UseMauiApp<App>()
                .UseMauiCommunityToolkit()
                .ConfigureSyncfusionToolkit()
                .ConfigureMauiHandlers(handlers =>
                {
#if IOS || MACCATALYST
    				handlers.AddHandler<Microsoft.Maui.Controls.CollectionView, Microsoft.Maui.Controls.Handlers.Items2.CollectionViewHandler2>();
#endif
                })
                .ConfigureFonts(fonts =>
                {
                    fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                    fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
                    fonts.AddFont("MaterialIcons-Regular.ttf", "MaterialIcons");
                });

            RegisterServices(builder);
            RegisterViewModels(builder);
            RegisterViews(builder);

#if DEBUG
            builder.Logging.AddDebug();
#endif



            return builder.Build();
        }


        private static void RegisterServices(MauiAppBuilder builder)
        {
            builder.Services.AddSingleton<IAuthService, FirebaseAuthService>();
            builder.Services.AddSingleton<IAppUserRepository, AppUserRepository>();
            builder.Services.AddSingleton<FirebaseStorageService>(); 
            builder.Services.AddSingleton<IBanknoteRepository, BanknoteFirebaseService>();
            builder.Services.AddSingleton<IAppLogger, LogService>();
        }

        private static void RegisterViewModels(MauiAppBuilder builder)
        {
            builder.Services.AddTransient<SignInViewModel>();
            builder.Services.AddTransient<SignUpViewModel>();
            builder.Services.AddTransient<HomeViewModel>();
            builder.Services.AddTransient<AddViewModel>();
            builder.Services.AddTransient<ProfileViewModel>();
            builder.Services.AddTransient<SearchViewModel>();
            builder.Services.AddTransient<UsersListViewModel>();
            builder.Services.AddTransient<AccountViewModel>();
            builder.Services.AddTransient<WelcomeViewModel>();
            builder.Services.AddSingleton<AppShellViewModel>();
        }

        private static void RegisterViews(MauiAppBuilder builder)
        {
            builder.Services.AddTransient<SignInView>();
            builder.Services.AddTransient<SignUpView>();
            builder.Services.AddTransient<HomeFragment>();
            builder.Services.AddTransient<AddFragment>();
            builder.Services.AddTransient<ProfileFragment>();
            builder.Services.AddTransient<SearchFragment>();
            builder.Services.AddTransient<UsersListView>();
            builder.Services.AddTransient<AccountView>();
            builder.Services.AddTransient<WelcomeView>();
            builder.Services.AddTransient<AppShell>();
        }
    }
}
