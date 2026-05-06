using Firebase.Auth;
using Firebase.Auth.Providers;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.Service.DBService.Firebase
{
    public class FirebaseAuthService : IAuthService
    {
        private FirebaseAuthClient? _authClient;
        private IAppLogger _logger;

        public FirebaseAuthService(IAppLogger logger)
        {
            _logger = logger;

            var config = new FirebaseAuthConfig()
            {
                // add new app: google console firebase => Add app => package name (right click on project name properties => debug => Aplication ID) => register app 
                //to find: google console firebase => BanknotopiaDB => BaknotopiaUser = > settings => project settings => general => your apps => google-services.json 
                ApiKey = "AIzaSyA5wwWBO2eZQArFkLEOaFrdQDfWkUy5Eh4", //google-services.json => current_key
                AuthDomain = "usersdb-f58c1.firebaseapp.com", //google-services.json => project_id + ".firebaseapp.com"
                Providers = new FirebaseAuthProvider[]
                {
                    new EmailProvider()
                }
            };
            _authClient = new FirebaseAuthClient(config);
        }

        public async Task<string> SignIn(string userEmail, string userPassword)
        {
            try
            {
                await _authClient!.SignInWithEmailAndPasswordAsync(userEmail, userPassword);
                return _authClient.User.Info.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                string errorMessage = ex.Message.Contains("INVALID_LOGIN_CREDENTIALS")
                    ? "אימייל או סיסמה שגויים!"
                    : "שגיאה לא ידועה!";
                _logger.LogDebug($"SignIn failed: {errorMessage}");
                throw new Exception(errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"SignIn failed: {ex.Message}");
                throw new Exception("ההתחברות נכשלה!");
            }
        }

        public async Task<string> CreateAuth(string email, string password)
        {
            try
            {
                await _authClient!.CreateUserWithEmailAndPasswordAsync(email, password);
                _logger.LogDebug($"Auth created for {email}");
                return _authClient.User.Uid;
            }
            catch (FirebaseAuthException ex)
            {
                string errorMessage = string.Empty;
                if (ex.Message.Contains("INVALID_EMAIL")) errorMessage = "כתובת אימייל לא תקינה!";
                if (ex.Message.Contains("EMAIL_EXISTS")) errorMessage = "האימייל כבר קיים במערכת!";
                if (ex.Message.Contains("WEAK_PASSWORD")) errorMessage = "הסיסמה חלשה מדי!";
                _logger.LogDebug($"CreateAuth failed: {ex.Message}");
                throw new Exception(errorMessage);
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"CreateAuth failed: {ex.Message}");
                throw new Exception("יצירת המשתמש נכשלה!");
            }
        }

        public async Task RemoveAuth(string email, string password)
        {
            try
            {
                await _authClient!.SignInWithEmailAndPasswordAsync(email, password);
                await _authClient.User.DeleteAsync();
                _logger.LogDebug($"Auth removed for {email}");
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"RemoveAuth failed: {ex.Message}");
                throw new Exception("מחיקת המשתמש נכשלה!");
            }
        }

        public Task SignOut()
        {
            throw new NotImplementedException();
        }
    }

}