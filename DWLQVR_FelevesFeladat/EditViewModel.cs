using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace DWLQVR_FelevesFeladat
{
    [QueryProperty(nameof(Photo), "Photo")]
    public partial class EditViewModel : ObservableObject
    {
        [ObservableProperty]
        private PhotoEntry? photo;

        [ObservableProperty]
        private string? editName;

        [ObservableProperty]
        private string? editDescription;

        partial void OnPhotoChanged(PhotoEntry? value)
        {
            if (value != null)
            {
                EditName = value.UserFileName;
                EditDescription = value.Description;
            }
        }

        [RelayCommand]
        public async Task SaveChangesAsync()
        {
            if (Photo == null) return;

            if (string.IsNullOrWhiteSpace(EditName))
            {
                await Shell.Current.DisplayAlert("Hiba", "A nev nem lehet ures!", "OK");
                return;
            }

            Photo.UserFileName = EditName.Trim();
            Photo.Description = EditDescription?.Trim() ?? "";

            await DatabaseService.Instance.SavePhotoAsync(Photo);
            await Shell.Current.GoToAsync("..");
        }

        [RelayCommand]
        public async Task DeletePhotoAsync()
        {
            if (Photo == null) return;

            bool confirm = await Shell.Current.DisplayAlert("Torles", "Biztosan torlod ezt a fotot?", "Igen", "Megse");
            if (!confirm) return;

            await DatabaseService.Instance.DeletePhotoAsync(Photo);
            await Shell.Current.GoToAsync("..");
        }
    }
}