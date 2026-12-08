using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class CulturesController : ConsoleModuleController
{
    private readonly ICultureService _cultures;

    public CulturesController(ConsoleView view, ICultureService cultures) : base(view) =>
        _cultures = cultures;

    public void Executer() => Gerer(() =>
    {
        View.Titre("Cultures");
        View.Ligne("1. Ajouter  2. Lister  3. Prêtes à récolter  4. Rechercher  5. Modifier  6. Supprimer");
        switch (View.LireEntier("Choix : "))
        {
            case 1:
                _cultures.Ajouter(new Culture
                {
                    ParcelleId = View.LireEntier("Id parcelle : "),
                    Nom = View.LireTexte("Nom : "),
                    SuperficieOccupeeHa = View.LireDouble("Surface occupée ha : "),
                    DateSemis = View.LireDate("Date de semis : "),
                    CycleJours = View.LireEntier("Cycle en jours : ")
                });
                break;
            case 2:
                foreach (var culture in _cultures.ObtenirToutes())
                    View.Ligne($"#{culture.Id} {culture.Nom} - {culture.Statut} - récolte prévue {culture.DateRecoltePrevue:d}");
                break;
            case 3:
                foreach (var culture in _cultures.PretesARecolter())
                    View.Ligne($"#{culture.Id} {culture.Nom} - prévue {culture.DateRecoltePrevue:d}");
                break;
            case 4:
                View.Ligne("1. Rechercher par nom  2. Rechercher par parcelle");
                var critereRecherche = View.LireEntier("Choix : ");
                while (critereRecherche != 1 && critereRecherche != 2)
                {
                    View.Ligne("Choix invalide.");
                    critereRecherche = View.LireEntier("Choix : ");
                }
                var resultats = critereRecherche == 1
                    ? _cultures.Rechercher(View.LireTexte("Nom ou partie du nom : "))
                    : _cultures.Rechercher(parcelleId: View.LireEntier("Id parcelle : "));
                foreach (var culture in resultats)
                    View.Ligne($"#{culture.Id} {culture.Nom} - parcelle {culture.ParcelleId}");
                break;
            case 5:
                var idModifier = View.LireEntier("Id culture : ");
                var cultureAModifier = _cultures.Obtenir(idModifier);
                cultureAModifier.Nom = View.LireTexte($"Nom ({cultureAModifier.Nom}) : ");
                cultureAModifier.SuperficieOccupeeHa = View.LireDouble($"Surface ({cultureAModifier.SuperficieOccupeeHa}) : ");
                cultureAModifier.CycleJours = View.LireEntier($"Cycle ({cultureAModifier.CycleJours}) : ");
                _cultures.Modifier(cultureAModifier);
                break;
            case 6:
                _cultures.Supprimer(View.LireEntier("Id culture : "));
                View.Ligne("Culture supprimée.");
                break;
        }
    });
}
