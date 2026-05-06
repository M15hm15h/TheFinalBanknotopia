using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BanknotopiaFirebase.Service
{
    public class CameraService
    {
        public async Task<Stream?> TakePhotoAsync()
        {
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                    throw new Exception("Camera is not available");

                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo == null) return null;

                return await photo.OpenReadAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to take photo: {ex.Message}");
            }
        }


        public async Task<Stream?> PickFromGalleryAsync()
        {
            try
            {
                var photo = await MediaPicker.Default.PickPhotoAsync();
                if (photo == null) return null;

                return await photo.OpenReadAsync();
            }
            catch (Exception ex)
            {
                throw new Exception($"Failed to pick photo: {ex.Message}");
            }
        }
    }
}
