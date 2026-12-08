using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class DepensesController : ConsoleModuleController
{
    private readonly IDepenseService _depenses;

    public DepensesController(ConsoleView view, IDepenseService depenses) : base(view) =>
        _depenses = depenses;

    public void Executer() => Gerer(() =>
    {
        View.Titre("Dépenses");
        View.Ligne("1. Ajouter  2. Lister  3. Total culture  4. Rechercher  5. Rechercher catégorie/période  6. Totaux par catégorie  7. Supprimer");
        switch (View.LireEntier("Choix : "))
        {
            case 1:
                var categorie = View.LireEnum<CategorieDepense>("Catégorie (Semence, Engrais, etc.) : ");
                _depenses.Ajouter(new Depense
                {
                    CultureId = View.LireEntier("Id culture : "),
                    Categorie = categorie,
                    Description = View.LireTexte("Description : "),
                    Montant = View.LireDecimal("Montant : "),
                    Date = DateTime.Now
                });
                break;
            case 2:
                foreach (var depense in _depenses.ObtenirToutes())
                    View.Ligne($"#{depense.Id} Culture {depense.CultureId} - {depense.Categorie} - {depense.Montant:C}");
                break;
            case 3:
                var cultureIdTotal = View.LireEntier("Id culture : ");
                View.Ligne($"Total : {_depenses.TotalCulture(cultureIdTotal):C}");
                break;
            case 4:
                var cultureIdRecherche = View.LireEntier("Id culture (0 pour toutes) : ");
                foreach (var depense in _depenses.Rechercher(cultureIdRecherche == 0 ? null : cultureIdRecherche))
                    View.Ligne($"#{depense.Id} Culture {depense.CultureId} - {depense.Categorie} - {depense.Montant:C}");
                break;
            case 5:
                var cultureIdFiltre = View.LireEntier("Id culture (0 pour toutes) : ");
                var categorieFiltre = View.LireEnumOptionnel<CategorieDepense>("Catégorie (vide pour toutes) : ");
                var debut = View.LireDate("Date début (jour/mois/année) : ");
                var fin = View.LireDate("Date fin (jour/mois/année) : ");
                foreach (var depense in _depenses.Rechercher(
                    cultureIdFiltre == 0 ? null : cultureIdFiltre, categorieFiltre, debut, fin))
                    View.Ligne($"#{depense.Id} Culture {depense.CultureId} - {depense.Categorie} - {depense.Montant:C} - {depense.Date:d}");
                break;
            case 6:
                foreach (var total in _depenses.TotauxParCategorie())
                    View.Ligne($"{total.Key} : {total.Value:C}");
                break;
            case 7:
                _depenses.Supprimer(View.LireEntier("Id dépense : "));
                break;
        }
    });
}
