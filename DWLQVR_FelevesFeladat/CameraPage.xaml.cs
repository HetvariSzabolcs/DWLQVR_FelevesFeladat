namespace DWLQVR_FelevesFeladat
{
    public partial class CameraPage : ContentPage
    {
        public CameraPage()
        {
            InitializeComponent();
        }

        protected override void OnAppearing()
        {
            base.OnAppearing();
            (BindingContext as CameraViewModel)?.StartCompass();
        }

        protected override void OnDisappearing()
        {
            base.OnDisappearing();
            (BindingContext as CameraViewModel)?.StopCompass();
        }
    }
}