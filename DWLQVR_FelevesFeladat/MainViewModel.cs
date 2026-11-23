using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;

namespace DWLQVR_FelevesFeladat
{
    public partial class MainViewModel : ObservableObject
    {
        [ObservableProperty]
        private ObservableCollection<PhotoEntry> savedPhotos = new();

        [RelayCommand]
        public async Task LoadPhotosAsync()
        {
            var items = await DatabaseService.Instance.GetPhotosAsync();
            SavedPhotos.Clear();
            foreach (var item in items)
                SavedPhotos.Add(item);
        }

        [RelayCommand]
        public async Task GoToCameraAsync()
        {
            await Shell.Current.GoToAsync(nameof(CameraPage));
        }

        [RelayCommand]
        public async Task OpenPhotoAsync(PhotoEntry? selectedPhoto)
        {
            if (selectedPhoto == null) return;

            await Shell.Current.GoToAsync(nameof(EditPage), new Dictionary<string, object>
            {
                ["Photo"] = selectedPhoto
            });
        }
    }
}