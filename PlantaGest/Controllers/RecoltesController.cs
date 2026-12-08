using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class RecoltesController : ConsoleModuleController
{
    private readonly IRecolteService _recoltes;

    public RecoltesController(ConsoleView view, IRecolteService recoltes) : base(view) =>
        _recoltes = recoltes;

    public void Executer() => Gerer(() =>
    {
        View.Titre("Récoltes");
        View.Ligne("1. Ajouter  2. Lister  3. Rechercher culture  4. Rechercher période  5. Supprimer");
        switch (View.LireEntier("Choix : "))
        {
            case 1:
                _recoltes.Ajouter(new Recolte
                {
                    CultureId = View.LireEntier("Id culture : "),
                    Date = View.LireDate("Date récolte : "),
                    QuantiteKg = View.LireDouble("Quantité kg : ")
                });
                break;
            case 2:
                foreach (var recolte in _recoltes.ObtenirToutes())
                    View.Ligne($"#{recolte.Id} Culture {recolte.CultureId} - {recolte.QuantiteKg} kg - {recolte.Date:d}");
                break;
            case 3:
                var cultureId = View.LireEntier("Id culture (0 pour toutes) : ");
                foreach (var recolte in _recoltes.Rechercher(cultureId == 0 ? null : cultureId))
                    View.Ligne($"#{recolte.Id} Culture {recolte.CultureId} - {recolte.QuantiteKg} kg - {recolte.Date:d}");
                break;
            case 4:
                var debut = View.LireDate("Date début (jour/mois/année) : ");
                var fin = View.LireDate("Date fin (jour/mois/année) : ");
                foreach (var recolte in _recoltes.Rechercher(null, debut, fin))
                    View.Ligne($"#{recolte.Id} Culture {recolte.CultureId} - {recolte.QuantiteKg} kg - {recolte.Date:d}");
                break;
            case 5:
                _recoltes.Supprimer(View.LireEntier("Id récolte : "));
                break;
        }
    });
}
