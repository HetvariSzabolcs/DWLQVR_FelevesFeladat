using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DWLQVR_FelevesFeladat
{
    public partial class CameraViewModel : ObservableObject
    {
        [ObservableProperty]
        private double heading;

        [ObservableProperty]
        private double needleRotation;

        [ObservableProperty]
        private string directionText = "Nincs szenzor";

        [ObservableProperty]
        private string? imagePath;

        [ObservableProperty]
        private string? userFileName;

        [ObservableProperty]
        private string? userDescription;

        public void StartCompass()
        {
            try
            {
                if (Compass.Default.IsSupported && !Compass.Default.IsMonitoring)
                {
                    Compass.Default.ReadingChanged += Compass_ReadingChanged;
                    Compass.Default.Start(SensorSpeed.UI);
                }
            }
            catch { DirectionText = "Szenzor hiba"; }
        }

        public void StopCompass()
        {
            try
            {
                if (Compass.Default.IsSupported && Compass.Default.IsMonitoring)
                {
                    Compass.Default.ReadingChanged -= Compass_ReadingChanged;
                    Compass.Default.Stop();
                }
            }
            catch { }
        }

        private void Compass_ReadingChanged(object? sender, CompassChangedEventArgs e)
        {
            MainThread.BeginInvokeOnMainThread(() =>
            {
                Heading = e.Reading.HeadingMagneticNorth;
                NeedleRotation = -Heading;
                DirectionText = GetDirection(Heading);
            });
        }

        private string GetDirection(double deg)
        {
            if (deg >= 315 || deg < 45) return "Eszak (N)";
            if (deg >= 45 && deg < 135) return "Kelet (E)";
            if (deg >= 135 && deg < 225) return "Del (S)";
            return "Nyugat (W)";
        }

        [RelayCommand]
        public async Task TakePhotoAsync()
        {
            try
            {
                if (!MediaPicker.Default.IsCaptureSupported)
                {
                    await Shell.Current.DisplayAlert("Hiba", "A kamera nem tamogatott ezen az eszkozon.", "OK");
                    return;
                }

                var photo = await MediaPicker.Default.CapturePhotoAsync();
                if (photo == null) return;

                string fileName = $"{Guid.NewGuid()}.jpg";
                string localPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

                using Stream source = await photo.OpenReadAsync();
                using FileStream dest = File.OpenWrite(localPath);
                await source.CopyToAsync(dest);

                ImagePath = localPath;
            }
            catch (Exception ex)
            {
                await Shell.Current.DisplayAlert("Kamera hiba", ex.Message, "OK");
            }
        }

        [RelayCommand]
        public async Task SaveEntryAsync()
        {
            if (string.IsNullOrWhiteSpace(ImagePath))
            {
                await Shell.Current.DisplayAlert("Hiba", "Eloszor keszits egy fotot!", "OK");
                return;
            }

            if (string.IsNullOrWhiteSpace(UserFileName))
            {
                await Shell.Current.DisplayAlert("Hiba", "Adj nevet a fotonak!", "OK");
                return;
            }

            var entry = new PhotoEntry
            {
                FilePath = ImagePath,
                UserFileName = UserFileName.Trim(),
                Description = UserDescription?.Trim() ?? "",
                CompassDirection = DirectionText,
                HeadingDegrees = Heading,
                CreatedAt = DateTime.Now
            };

            await DatabaseService.Instance.SavePhotoAsync(entry);
            await Shell.Current.GoToAsync("..");
        }
    }
}