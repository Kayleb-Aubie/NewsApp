using NewsApp.Models;
using NewsApp.ViewModels;

namespace NewsApp
{
    public partial class MainPage : ContentPage
    {
        private readonly NewsViewModel _vm;

        public MainPage(NewsViewModel vm)
        {
            InitializeComponent();
            BindingContext = _vm = vm;
        }
        
        protected override async void OnAppearing()
        { 
            base.OnAppearing(); await _vm.ChargerArticles(); 
        }

        // Recherche en temps réel — remplace OnSearch et OnSearchTextChanged
        private void OnSearchTextChanged(object s, TextChangedEventArgs e) => _vm.FiltrerLocalement(e.NewTextValue);

        // Filtre catégorie — inchangé
        private async void OnCategoryClicked(object s, EventArgs e)
        { 
            if (s is Button b) 
                await _vm.ChargerArticles(b.Text); 
        }

        // Navigation vers détail — remplace le DisplayAlert
        private async void OnSelectionChanged(object s, SelectionChangedEventArgs e)
        {
            if (e.CurrentSelection.FirstOrDefault() is Article a)
            {
                await Shell.Current.GoToAsync("detail", new Dictionary<string, object> { { "Article", a } });

                ArticleCollection.SelectedItem = null;
            }
        }

        // Navigation bas de page — inchangée
        private async void OnHomeClicked(object s, EventArgs e)
        { 
            SearchBar.Text = string.Empty;
            await _vm.ChargerArticles(); 
        }

        private async void OnFavoritesClicked(object s, EventArgs e) => await Shell.Current.GoToAsync("FavorisPage");

        private async void OnProfileClicked(object s, EventArgs e) => await Shell.Current.GoToAsync("ProfilPage");

        private async void OnRefresh(object s, EventArgs e) => await _vm.ChargerArticles();
    }
}