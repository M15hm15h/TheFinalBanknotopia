using Firebase.Storage;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.Service.DBService.Firebase
{
    public class FirebaseStorageService
    {
        private readonly string _storageBucket = "usersdb-f58c1.firebasestorage.app"; // project-id.appspot.com


        public async Task<string> UploadImageAsync(Stream imageStream, string fileName)
        {
            try
            {
                var storage = new FirebaseStorage(_storageBucket);

                var downloadUrl = await storage
                    .Child("banknotes")
                    .Child(fileName)
                    .PutAsync(imageStream);

                return downloadUrl;
            }
            catch (Exception ex)
            {
                throw new Exception($"Upload failed: {ex.Message}");
            }
        }

        public async Task DeleteImageAsync(string imageUrl)
        {
            try
            {
                var storage = new FirebaseStorage(_storageBucket);
                await storage
                    .Child("banknotes")
                    .Child(GetFileNameFromUrl(imageUrl))
                    .DeleteAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Delete failed: {ex.Message}");
            }
        }

        private string GetFileNameFromUrl(string url)
        {
            Uri uri = new Uri(url);
            return Path.GetFileName(uri.LocalPath);
        }
    }
}
