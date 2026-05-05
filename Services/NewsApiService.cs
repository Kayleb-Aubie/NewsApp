// Service du api

using NewsApp.Models;
using System.Net.Http.Json;

namespace NewsApp.Services
{
    public class NewsApiService
    {
        private readonly HttpClient _http;

        public NewsApiService(HttpClient http)
        {
            _http = http;
        }

        public async Task<(List<Article> articles, bool estFallback)> GetArticles(string categorie = "Tout") // categorie par défaut = "Tout"
        {
            try
            {
                string cat = categorie == "Tout" ? "" : $"&category={categorie.ToLower()}"; // pour la categorie

                var rep = await _http.GetFromJsonAsync<NewsApiReponse>($"{Constants.BaseUrl}top-headlines?country=us{cat}&pageSize=10&apiKey={Constants.NewsApiKey}"); // call à l'API de newsapi.org // Ne fonctionne pas apres 100 calls donc si sa va en local ses encose les 100 calls on ete surpasser

                return (rep?.Articles ?? new(), false); // retourne les articles sensa sa va sur fallback
            }
            catch
            {
                return (GetArticlesLocaux(), true); // Fallback = articles du Devoir 03
            }
        }

        private List<Article> GetArticlesLocaux() => new()
        {
            new Article
            {
                Title = "Politique : Actualité à la chambre des communes du Canada",
                Description = "Le Parlement adopte une nouvelle loi environnementale.",
                UrlToImage = "news1.png",
                Content = "Texte complet de l'article...",
                Source = new ArticleSource { Name = "Radio Canada" },
                PublishedAt = "2h"
            },
            new Article
            {
                Title = "Sport : Ligue des champions",
                Description = "Les quarts de finales débutent ce mois d'avril.",
                UrlToImage = "news2.png",
                Content = "Analyse complète des matchs...",
                Source = new ArticleSource { Name = "UEFA.com" },
                PublishedAt = "5h"
            },
            new Article
            {
                Title = "Cinéma : Offre du weekend",
                Description = "Un nouveau film bat des records d'audience.",
                UrlToImage = "news3.png",
                Content = "Découvrez les coulisses du succès...",
                Source = new ArticleSource { Name = "CinéBuzz" },
                PublishedAt = "1j"
            },
            new Article
            {
                Title = "Technologie : Microsoft investit dans l’IA en Afrique",
                Description = "Un centre de recherche basé au Kenya va ouvrir ses portes.",
                UrlToImage = "news4.png",
                Source = new ArticleSource { Name = "New York Times" },
                PublishedAt = "1j"
            },
            new Article
            {
                Title = "Cinéma : Festival de Cannes ",
                Description = "Le cinéma francophone brille sur la Croisette.",
                UrlToImage = "news5.png",
                Source = new ArticleSource { Name = "Variety" },
                PublishedAt = "2j"
            },
            new Article
            {
                Title = "Sport : Formule 1 - Grand Prix de Bahreïn",
                Description = "Verstappen signe une victoire écrasante dans ce prestigieux tournoi .",
                UrlToImage = "news6.png",
                Source = new ArticleSource { Name = "F1 Magazine" },
                PublishedAt = "3j"
            },
            new Article
            {
                Title = "Technologie : Révolution des puces IA",
                Description = "NVIDIA et AMD dévoilent une nouvelle génération de processeurs dédiés à l'intelligence artificielle.",
                UrlToImage = "news7.png",
                Source = new ArticleSource { Name = "TechCrunch" },
                PublishedAt = "5h"
            }
        };

    }
}