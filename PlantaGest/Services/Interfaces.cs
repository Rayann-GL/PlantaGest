using PlantaGest.Models;

namespace PlantaGest.Services;

public interface IAgriculteurService
{
    Agriculteur Creer(Agriculteur agriculteur);
    Agriculteur Obtenir();
    Agriculteur Modifier(Agriculteur agriculteur);
}

public interface IBailleurService
{
    Bailleur Ajouter(Bailleur bailleur);
    Bailleur Obtenir(int id);
    IReadOnlyList<Bailleur> Rechercher(string nom);
    IReadOnlyList<Bailleur> ObtenirTous();
    IReadOnlyList<Parcelle> ObtenirParcelles(int id);
    decimal ObtenirTotalLoyers(int id);
    Bailleur Modifier(Bailleur bailleur);
    void Supprimer(int id);
}

public interface IParcelleService
{
    Parcelle Ajouter(Parcelle parcelle);
    IReadOnlyList<Parcelle> ObtenirToutes();
    IReadOnlyList<Parcelle> Rechercher(string texte);
    IReadOnlyList<Parcelle> Filtrer(StatutParcelle statut);
    Parcelle Modifier(Parcelle parcelle);
    void Supprimer(int id);
    double SurfaceDisponible(int id);
}

public interface ICultureService
{
    Culture Ajouter(Culture culture);
    Culture Obtenir(int id);
    IReadOnlyList<Culture> ObtenirToutes();
    IReadOnlyList<Culture> Rechercher(string? texte = null, int? parcelleId = null);
    Culture Modifier(Culture culture);
    void Supprimer(int id);
    IReadOnlyList<Culture> PretesARecolter();
}

public interface IDepenseService
{
    Depense Ajouter(Depense depense);
    IReadOnlyList<Depense> ObtenirToutes();
    IReadOnlyList<Depense> Rechercher(int? cultureId = null, CategorieDepense? categorie = null, DateTime? debut = null, DateTime? fin = null);
    void Supprimer(int id);
    decimal TotalCulture(int cultureId);
    decimal TotalCategorie(CategorieDepense categorie);
    IReadOnlyDictionary<CategorieDepense, decimal> TotauxParCategorie();
}

public interface IRecolteService
{
    Recolte Ajouter(Recolte recolte);
    IReadOnlyList<Recolte> ObtenirToutes();
    IReadOnlyList<Recolte> Rechercher(int? cultureId = null, DateTime? debut = null, DateTime? fin = null);
    void Supprimer(int id);
}

public interface IRendementService
{
    double RendementCulture(int cultureId);
    double RendementParcelle(int parcelleId);
    IReadOnlyDictionary<string, double> RendementMoyenParType();
    IReadOnlyList<(Culture Culture, double Rendement)> ClassementCultures();
    IReadOnlyList<(Parcelle Parcelle, double Rendement)> ClassementParcelles();
    IReadOnlyDictionary<int, double> RendementParAnnee();
}
