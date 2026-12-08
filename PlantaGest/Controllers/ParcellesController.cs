using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class ParcellesController : ConsoleModuleController
{
    private readonly IParcelleService _parcelles;

    public ParcellesController(ConsoleView view, IParcelleService parcelles) : base(view) =>
        _parcelles = parcelles;

    public void Executer() => Gerer(() =>
    {
        View.Titre("Parcelles");
        View.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Surface disponible  5. Modifier  6. Supprimer  7. Filtrer");
        switch (View.LireEntier("Choix : "))
        {
            case 1:
                var statut = View.LireEnum<StatutParcelle>("Statut (Propre/Louee) : ");
                var parcelle = new Parcelle
                {
                    Nom = View.LireTexte("Nom : "),
                    SuperficieHa = View.LireDouble("Superficie ha : "),
                    Localisation = View.LireTexte("Localisation : "),
                    Statut = statut,
                    AgriculteurId = 1
                };
                if (statut == StatutParcelle.Louee)
                {
                    parcelle.BailleurId = View.LireEntier("Id bailleur : ");
                    parcelle.CoutLocation = View.LireDecimal("Coût location : ");
                }
                _parcelles.Ajouter(parcelle);
                break;
            case 2:
                foreach (var item in _parcelles.ObtenirToutes())
                    View.Ligne($"#{item.Id} {item.Nom} - {item.SuperficieHa} ha - {item.Statut}");
                break;
            case 3:
                foreach (var item in _parcelles.Rechercher(View.LireTexte("Recherche : ")))
                    View.Ligne($"#{item.Id} {item.Nom} - {item.Localisation}");
                break;
            case 4:
                var id = View.LireEntier("Id parcelle : ");
                View.Ligne($"Surface disponible : {_parcelles.SurfaceDisponible(id):0.##} ha");
                break;
            case 5:
                var idModifier = View.LireEntier("Id parcelle : ");
                var parcelleAModifier = _parcelles.ObtenirToutes().First(p => p.Id == idModifier);
                parcelleAModifier.Nom = View.LireTexte($"Nom ({parcelleAModifier.Nom}) : ");
                parcelleAModifier.SuperficieHa = View.LireDouble($"Superficie ({parcelleAModifier.SuperficieHa}) : ");
                parcelleAModifier.Localisation = View.LireTexte($"Localisation ({parcelleAModifier.Localisation}) : ");
                _parcelles.Modifier(parcelleAModifier);
                break;
            case 6:
                _parcelles.Supprimer(View.LireEntier("Id parcelle : "));
                View.Ligne("Parcelle supprimée.");
                break;
            case 7:
                var statutFiltre = View.LireEnum<StatutParcelle>("Statut (Propre/Louee) : ");
                foreach (var item in _parcelles.Filtrer(statutFiltre))
                    View.Ligne($"#{item.Id} {item.Nom} - {item.SuperficieHa} ha");
                break;
        }
    });
}
