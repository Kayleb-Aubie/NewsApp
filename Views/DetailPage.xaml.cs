using NewsApp.Models;
using NewsApp;

namespace NewsApp;

[QueryProperty(nameof(Article), "Article")]
public partial class DetailPage : ContentPage
{
    public DetailPage()
    {
        InitializeComponent();
    }

    public Article Article
    {
        set => BindingContext = value;
    }

    // Bouton Lire l'article complet
    private async void OnLire(object s, EventArgs e)
    {
        if (BindingContext is Article a && !string.IsNullOrEmpty(a.Url))
            await Launcher.OpenAsync(a.Url);
    }

    // Bouton Partager
    private async void OnPartager(object s, EventArgs e)
    {
        if (BindingContext is Article a && !string.IsNullOrEmpty(a.Url))
            await Share.RequestAsync(new ShareTextRequest { Title = a.Titre, Uri = a.Url });
    }

    // Bouton Ajouter aux favoris
    private void OnFavori(object s, EventArgs e)
    {
        if (BindingContext is Article a)
        {
            a.EstFavori = !a.EstFavori;
        }
    }
}