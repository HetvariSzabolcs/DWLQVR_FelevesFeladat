namespace DWLQVR_FelevesFeladat
{
    public partial class MainPage : ContentPage
    {
        public MainPage()
        {
            InitializeComponent();
        }

        protected override async void OnAppearing()
        {
            base.OnAppearing();
            if (BindingContext is MainViewModel vm)
            {
                await vm.LoadPhotosCommand.ExecuteAsync(null);
            }
        }
    }
}