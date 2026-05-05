// Viewmodel

using NewsApp.Models;
using NewsApp.Services;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Linq;

namespace NewsApp.ViewModels
{
    public class NewsViewModel : INotifyPropertyChanged
    {
        public event PropertyChangedEventHandler PropertyChanged; // Implementation pour linterface INotifyPropertyChanged

        void Notify(string p) => PropertyChanged?.Invoke(this, new(p)); // Méthode d'aide pour déclencher les notifications de changement de propriété

        private readonly NewsApiService _service; // Service pour récupérer les articles de nouvelles

        public NewsViewModel(NewsApiService s) { _service = s; } // Constructeur qui injecte le service de récupération des articles

        private List<Article> _tousLesArticles = new(); // Stocke tous les articles récupérés pour permettre le filtrage local sans refaire une requête réseau
        private ObservableCollection<Article> _articles = new(); // Collection observable pour les articles affichés, liée à l'interface utilisateur

        public ObservableCollection<Article> Articles // Propriété publique pour les articles affichés, avec notification de changement
        { 
          get => _articles;
          private set { _articles = value; Notify(nameof(Articles)); } 
        }

        private bool _estEnChargement; // Indique si les articles sont en cours de chargement, pour afficher un indicateur de chargement dans l'interface utilisateur
        public bool EstEnChargement // Propriété publique pour indiquer si les articles sont en cours de chargement, avec notification de changement
        {
            get => _estEnChargement; 
            set 
            {
                _estEnChargement = value;
                Notify(nameof(EstEnChargement));
            }
        }

        private bool _estFallback; // Indique si les articles affichés sont des données de secours (fallback) en cas d'échec de la récupération depuis l'API, pour informer l'utilisateur
        public bool EstFallback // Propriété publique pour indiquer si les articles affichés sont des données de secours, avec notification de changement
        {
            get => _estFallback;
            set { _estFallback = value; Notify(nameof(EstFallback)); }
        }

        private bool _estFavori; // Pour favori
        public bool EstFavori
        {
            get => _estFavori;
            set
            {
                _estFavori = value;
                Notify(nameof(EstFavori));
            }
        }

        private string _recherche = string.Empty;

        public string NbResultats => $"{Articles.Count} résultat(s)";
        public bool AfficherCompteur => !string.IsNullOrWhiteSpace(_recherche);

        public async Task ChargerArticles(string categorie = "Tout") // Méthode asynchrone pour charger les articles depuis le service, avec une catégorie optionnelle pour filtrer les résultats
        {
            EstEnChargement = true;
            var (articles, fallback) = await _service.GetArticles(categorie);
            _tousLesArticles = articles;
            Articles = new ObservableCollection<Article>(articles);
            EstFallback = fallback;
            EstEnChargement = false;
            Notify(nameof(AfficherCompteur));
            Notify(nameof(NbResultats));
        }

        public void FiltrerLocalement(string recherche) // Méthode pour filtrer les articles localement en fonction d'une chaîne de recherche, sans refaire une requête réseau
        {
            _recherche = recherche ?? string.Empty;

            if (string.IsNullOrWhiteSpace(_recherche))
                Articles = new(_tousLesArticles);
            else
                Articles = new(_tousLesArticles.Where(a =>
                    a.Title.Contains(_recherche, StringComparison.OrdinalIgnoreCase) ||
                    (a.Description?.Contains(_recherche, StringComparison.OrdinalIgnoreCase) ?? false)));

            Notify(nameof(AfficherCompteur));
            Notify(nameof(NbResultats));
        }
    }
}