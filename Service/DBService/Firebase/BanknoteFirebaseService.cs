using BanknotopiaFirebase.Models;
using BanknotopiaFirebase.Service.DBService;
using BanknotopiaFirebase.Service.DBService.Firebase;
using Firebase.Database.Query;

namespace BanknotopiaFirebase.Service.Firebase
{
    public class BanknoteFirebaseService : FirebaseRealtimeService, IBanknoteRepository
    {
        private readonly FirebaseStorageService _storageService;
        private readonly IAppLogger _logger;

        public BanknoteFirebaseService(FirebaseStorageService storageService, IAppLogger logger)
        {
            _storageService = storageService;
            _logger = logger;
        }

        public async Task<string> AddAsync(Banknote banknote, Stream image1, Stream image2)
        {
            try
            {
                string fileName1 = $"{banknote.UserId}_{Guid.NewGuid()}_front.jpg";
                string fileName2 = $"{banknote.UserId}_{Guid.NewGuid()}_back.jpg";

                banknote.PicUrl1 = await _storageService.UploadImageAsync(image1, fileName1);
                banknote.PicUrl2 = await _storageService.UploadImageAsync(image2, fileName2);

                var result = await _firebaseClient!
                    .Child("banknotes")
                    .Child(banknote.UserId)
                    .PostAsync(new
                    {
                        PicUrl1 = banknote.PicUrl1,
                        PicUrl2 = banknote.PicUrl2,
                        Continent = banknote.Continent,
                        Country = banknote.Country,
                        Name = banknote.Name,
                        Value = banknote.Value,
                        Year = banknote.Year,
                        UserId = banknote.UserId
                    });

                return result.Key;
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"AddAsync failed: {ex.Message}");
                throw new Exception("Failed to add banknote");
            }
        }

        public async Task<List<Banknote>> GetByUserIdAsync(string userId)
        {
            try
            {
                var result = await _firebaseClient!
                    .Child("banknotes")
                    .Child(userId)
                    .OnceAsync<Banknote>();

                return result.Select(b =>
                {
                    var note = b.Object;
                    note.FirebaseKey = b.Key;
                    return note;
                }).ToList();
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"GetByUserIdAsync failed: {ex.Message}");
                throw new Exception("Failed to retrieve banknotes");
            }
        }

        public async Task<List<Banknote>> GetAllAsync()
        {
            try
            {
                var allUsers = await _firebaseClient!
                    .Child("banknotes")
                    .OnceAsync<object>();

                var allBanknotes = new List<Banknote>();

                foreach (var user in allUsers)
                {
                    var userBanknotes = await _firebaseClient!
                        .Child("banknotes")
                        .Child(user.Key)
                        .OnceAsync<Banknote>();

                    allBanknotes.AddRange(userBanknotes.Select(b =>
                    {
                        var note = b.Object;
                        note.FirebaseKey = b.Key;
                        return note;
                    }));
                }

                return allBanknotes;
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"GetAllAsync failed: {ex.Message}");
                throw new Exception("Failed to retrieve all banknotes");
            }
        }

        public async Task UpdateAsync(Banknote banknote, Stream? frontStream = null, Stream? backStream = null)
        {
            try
            {
                // Re-upload front photo only if a new one was provided
                if (frontStream != null)
                {
                    string fileName1 = $"{banknote.UserId}_{Guid.NewGuid()}_front.jpg";
                    banknote.PicUrl1 = await _storageService.UploadImageAsync(frontStream, fileName1);
                }

                // Re-upload back photo only if a new one was provided
                if (backStream != null)
                {
                    string fileName2 = $"{banknote.UserId}_{Guid.NewGuid()}_back.jpg";
                    banknote.PicUrl2 = await _storageService.UploadImageAsync(backStream, fileName2);
                }

                await _firebaseClient!
                    .Child("banknotes")
                    .Child(banknote.UserId)
                    .Child(banknote.FirebaseKey)
                    .PatchAsync(new
                    {
                        Continent = banknote.Continent,
                        Country = banknote.Country,
                        Name = banknote.Name,
                        Value = banknote.Value,
                        Year = banknote.Year,
                        PicUrl1 = banknote.PicUrl1,
                        PicUrl2 = banknote.PicUrl2
                    });
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"UpdateAsync failed: {ex.Message}");
                throw new Exception("Failed to update banknote!");
            }
        }

        public async Task DeleteAsync(Banknote banknote)
        {
            try
            {
                await _storageService.DeleteImageAsync(banknote.PicUrl1);
                await _storageService.DeleteImageAsync(banknote.PicUrl2);

                await _firebaseClient!
                    .Child("banknotes")
                    .Child(banknote.UserId)
                    .Child(banknote.FirebaseKey)
                    .DeleteAsync();
            }
            catch (Exception ex)
            {
                _logger.LogDebug($"DeleteAsync failed: {ex.Message}");
                throw new Exception("Failed to delete banknote!");
            }
        }
    }
}