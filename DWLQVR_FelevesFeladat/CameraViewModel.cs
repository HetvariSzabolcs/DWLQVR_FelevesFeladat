using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.Maui.Devices.Sensors;
using System.IO;
using System.Threading.Tasks;
using System;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Controls;

namespace DWLQVR_FelevesFeladat
{
    public partial class CameraViewModel : ObservableObject
    {
        [ObservableProperty]
        private double heading;

        [ObservableProperty]
        private string directionText = "Ismeretlen";

        [ObservableProperty]
        private string imagePath;

        [ObservableProperty]
        private string userDescription;

        public CameraViewModel()
        {
            if (Compass.Default.IsSupported)
            {
                Compass.Default.ReadingChanged += Compass_ReadingChanged;
                Compass.Default.Start(SensorSpeed.UI);
            }
        }

        private void Compass_ReadingChanged(object sender, CompassChangedEventArgs e)
        {
            Heading = e.Reading.HeadingMagneticNorth;
            DirectionText = GetDirection(Heading);
        }

        private string GetDirection(double heading)
        {
            if (heading >= 315 || heading < 45) return "Észak (N)";
            if (heading >= 45 && heading < 135) return "Kelet (E)";
            if (heading >= 135 && heading < 225) return "Dél (S)";
            return "Nyugat (W)";
        }

        [RelayCommand]
        public async Task TakePhotoAsync()
        {
            if (MediaPicker.Default.IsCaptureSupported)
            {
                FileResult photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo != null)
                {
                    string localFilePath = Path.Combine(FileSystem.CacheDirectory, photo.FileName);
                    using Stream sourceStream = await photo.OpenReadAsync();
                    using FileStream localFileStream = File.OpenWrite(localFilePath);
                    await sourceStream.CopyToAsync(localFileStream);

                    ImagePath = localFilePath;
                }
            }
        }

        [RelayCommand]
        public async Task SaveEntryAsync()
        {
            var newEntry = new PhotoEntry
            {
                FilePath = ImagePath,
                HeadingDegrees = Heading,
                CompassDirection = DirectionText,
                Description = UserDescription,
                CreatedAt = DateTime.Now
            };

            // Adatbázis mentés...

            // Űrlap törlése a mentés után
            ImagePath = null;
            UserDescription = string.Empty;

            // Mentés után egyből átvisszük a felhasználót a galériába
            await Shell.Current.GoToAsync(nameof(MainPage));
        }

        [RelayCommand]
        public async Task GoToGalleryAsync()
        {
            // Átnavigálunk a galéria oldalra
            await Shell.Current.GoToAsync(nameof(MainPage));
        }
    }
}