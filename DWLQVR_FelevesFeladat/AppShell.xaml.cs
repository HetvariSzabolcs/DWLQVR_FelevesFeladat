namespace DWLQVR_FelevesFeladat
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();
            Routing.RegisterRoute(nameof(CameraPage), typeof(CameraPage));
            Routing.RegisterRoute(nameof(EditPage), typeof(EditPage));
        }
    }
}