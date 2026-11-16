using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using Microsoft.Maui.Controls;
using System.Threading.Tasks;

namespace DWLQVR_FelevesFeladat
{
    public partial class MainViewModel : ObservableObject
    {
        // Ez a lista fog megjelenni a felületen
        [ObservableProperty]
        private ObservableCollection<PhotoEntry> savedPhotos = new();

        public MainViewModel()
        {
            // Ideiglenes tesztadat, amíg nincs kész az adatbázis
            savedPhotos.Add(new PhotoEntry
            {
                CompassDirection = "Észak (N)",
                HeadingDegrees = 12.5,
                Description = "Ez egy teszt fotó leírása."
            });
        }

        // Ez a parancs fut le, amikor az "Új Fotó Készítése" gombra kattintasz
        [RelayCommand]
        public async Task GoToCameraAsync()
        {
            // Átnavigálunk a kamera oldalra
            await Shell.Current.GoToAsync(nameof(CameraPage));
        }
    }
}