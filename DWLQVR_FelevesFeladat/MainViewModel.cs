using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace DWLQVR_FelevesFeladat
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<PhotoEntry> savedPhotos = new();

        public MainViewModel()
        {
            // Teszt adat, hogy lásd, hogyan néz ki a kártya
            savedPhotos.Add(new PhotoEntry
            {
                UserFileName = "Elso_Kiserlet",
                CompassDirection = "Észak (N)",
                HeadingDegrees = 12.5,
                CreatedAt = DateTime.Now
            });
        }

        [RelayCommand]
        public async Task GoToCameraAsync()
        {
            await Shell.Current.GoToAsync(nameof(CameraPage));
        }

        [RelayCommand]
        public async Task PhotoTappedAsync(PhotoEntry selectedPhoto)
        {
            if (selectedPhoto == null) return;

            // Példányosítjuk az új oldalt és átadjuk neki a fotót
            var editPage = new EditPage(selectedPhoto);

            // Rátesszük a navigációs veremre
            await Shell.Current.Navigation.PushAsync(editPage);
        }
    }
}