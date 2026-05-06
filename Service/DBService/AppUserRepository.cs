using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.Service.DBService.Firebase;
using Firebase.Database;
using Firebase.Database.Query;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaApp.Service.DBService
{
    public class AppUserRepository : FirebaseRealtimeService, IAppUserRepository
    {
        private readonly IAuthService _authService;
        private readonly IBanknoteRepository _banknoteRepo;
        private const string UsersNode = "Users";

        public AppUserRepository(IAuthService authService, IBanknoteRepository banknoteRepo) : base()
        {
            _authService = authService;
            _banknoteRepo = banknoteRepo;
        }

        public async Task<string> CreateAsync(User appUser)
        {
            string uid = await _authService.CreateAuth(appUser.UserEmail, appUser.UserPass);
            appUser.FirebaseId = uid;
            appUser.RegDate = DateTime.UtcNow;
            await _firebaseClient!
                .Child(UsersNode)
                .Child(uid)
                .PutAsync(appUser);
            return uid;
        }

        public async Task<User> SignInAsync(string userEmail, string userPassword)
        {
            string uid = await _authService.SignIn(userEmail, userPassword);
            return await GetUserByIdAsync(uid);
        }

        public async Task<User> GetUserByIdAsync(string userId)
        {
            var user = await _firebaseClient!
                .Child(UsersNode)
                .Child(userId)
                .OnceSingleAsync<User>();
            if (user != null)
                user.FirebaseId = userId;
            return user;
        }

        public async Task UpdateAsync(User appUser)
        {
            await _firebaseClient!
                .Child(UsersNode)
                .Child(appUser.FirebaseId)
                .PutAsync(appUser);
        }

        public async Task DeleteAsync(User appUser)
        {
            // Delete all banknotes belonging to this user first
            var banknotes = await _banknoteRepo.GetByUserIdAsync(appUser.FirebaseId);
            var deleteTasks = banknotes.Select(b => _banknoteRepo.DeleteAsync(b));
            await Task.WhenAll(deleteTasks);

            // Then delete the user record and auth
            await _firebaseClient!
                .Child(UsersNode)
                .Child(appUser.FirebaseId)
                .DeleteAsync();
            await _authService.RemoveAuth(appUser.UserEmail, appUser.UserPass);
        }

        public List<User> GetAllAsync()
        {
            var snapshot = _firebaseClient!
                .Child(UsersNode)
                .OnceAsync<User>()
                .GetAwaiter()
                .GetResult();
            return snapshot
                .Select(item =>
                {
                    item.Object.FirebaseId = item.Key;
                    return item.Object;
                })
                .ToList();
        }

        public async Task SetToAdmin(string userId)
        {
            await _firebaseClient!
                .Child(UsersNode)
                .Child(userId)
                .Child("IsAdmin")
                .PutAsync(true);
        }
    }
}