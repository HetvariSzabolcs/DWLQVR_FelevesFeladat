namespace DWLQVR_FelevesFeladat
{
    public partial class EditPage : ContentPage
    {
        private PhotoEntry _currentPhoto;

        // A konstruktor egyből megkapja a kiválasztott fotót
        public EditPage(PhotoEntry photo)
        {
            InitializeComponent();
            _currentPhoto = photo;

            // Felület kitöltése a kapott adatokkal
            LargeImage.Source = _currentPhoto.FilePath;
            NameEntry.Text = _currentPhoto.UserFileName;
            DirectionLabel.Text = _currentPhoto.CompassDirection;
            DateLabel.Text = _currentPhoto.CreatedAt.ToString("yyyy.MM.dd HH:mm");
        }

        private async void OnSaveClicked(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(NameEntry.Text))
            {
                await DisplayAlert("Hiba", "A nev nem lehet ures!", "OK");
                return;
            }

            // Frissítjük az objektumot
            _currentPhoto.UserFileName = NameEntry.Text;

            // TODO: Itt frissítsd az adatbázist is! (Pl. App.Database.Update(_currentPhoto);)

            await DisplayAlert("Siker", "A foto neve frissitve!", "OK");

            // Visszalépés a Galériába
            await Navigation.PopAsync();
        }
    }
}