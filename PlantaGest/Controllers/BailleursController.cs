using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class BailleursController : ConsoleModuleController
{
    private readonly IBailleurService _bailleurs;

    public BailleursController(ConsoleView view, IBailleurService bailleurs) : base(view) =>
        _bailleurs = bailleurs;

    public void Executer() => Gerer(() =>
    {
        View.Titre("Bailleurs");
        View.Ligne("1. Ajouter  2. Lister  3. Rechercher  4. Modifier  5. Supprimer  6. Parcelles/loyers");
        switch (View.LireEntier("Choix : "))
        {
            case 1:
                _bailleurs.Ajouter(new Bailleur
                {
                    Nom = View.LireTexte("Nom : "),
                    Telephone = View.LireTexte("Téléphone : ")
                });
                break;
            case 2:
                foreach (var bailleur in _bailleurs.ObtenirTous())
                    View.Ligne($"#{bailleur.Id} {bailleur.Nom} - {bailleur.Telephone}");
                break;
            case 3:
                foreach (var bailleur in _bailleurs.Rechercher(View.LireTexte("Nom à rechercher : ")))
                    View.Ligne($"#{bailleur.Id} {bailleur.Nom} - {bailleur.Telephone}");
                break;
            case 4:
                var idModifier = View.LireEntier("Id bailleur : ");
                var bailleurAModifier = _bailleurs.Obtenir(idModifier);
                bailleurAModifier.Nom = View.LireTexte($"Nom ({bailleurAModifier.Nom}) : ");
                bailleurAModifier.Telephone = View.LireTexte($"Téléphone ({bailleurAModifier.Telephone}) : ");
                _bailleurs.Modifier(bailleurAModifier);
                break;
            case 5:
                _bailleurs.Supprimer(View.LireEntier("Id bailleur : "));
                View.Ligne("Bailleur supprimé.");
                break;
            case 6:
                var idDetail = View.LireEntier("Id bailleur : ");
                foreach (var parcelle in _bailleurs.ObtenirParcelles(idDetail))
                    View.Ligne($"#{parcelle.Id} {parcelle.Nom} - loyer {parcelle.CoutLocation:C}");
                View.Ligne($"Total des loyers : {_bailleurs.ObtenirTotalLoyers(idDetail):C}");
                break;
        }
    });
}
