namespace NewsApp
{
    public partial class AppShell : Shell
    {
        public AppShell()
        {
            InitializeComponent();

            Routing.RegisterRoute("FavorisPage", typeof(FavorisPage));
            Routing.RegisterRoute("ProfilPage", typeof(ProfilPage));
            Routing.RegisterRoute("MainPage", typeof(MainPage));
            Routing.RegisterRoute("detail", typeof(DetailPage));

        }
    }
}