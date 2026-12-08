using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class RendementsController : ConsoleModuleController
{
    private readonly IRendementService _rendements;

    public RendementsController(ConsoleView view, IRendementService rendements) : base(view) =>
        _rendements = rendements;

    public void Executer() => Gerer(() =>
    {
        View.Titre("Rendements");
        View.Ligne("1. Culture  2. Parcelle  3. Types  4. Classement cultures  5. Classement parcelles  6. Rendement par année");
        switch (View.LireEntier("Choix : "))
        {
            case 1:
                var cultureId = View.LireEntier("Id culture : ");
                View.Ligne($"Rendement : {_rendements.RendementCulture(cultureId):0.##} kg/ha");
                break;
            case 2:
                var parcelleId = View.LireEntier("Id parcelle : ");
                View.Ligne($"Rendement : {_rendements.RendementParcelle(parcelleId):0.##} kg/ha");
                break;
            case 3:
                foreach (var item in _rendements.RendementMoyenParType())
                    View.Ligne($"{item.Key} : {item.Value:0.##} kg/ha");
                break;
            case 4:
                foreach (var item in _rendements.ClassementCultures())
                    View.Ligne($"{item.Culture.Nom} : {item.Rendement:0.##} kg/ha");
                break;
            case 5:
                foreach (var item in _rendements.ClassementParcelles())
                    View.Ligne($"{item.Parcelle.Nom} : {item.Rendement:0.##} kg/ha");
                break;
            case 6:
                foreach (var item in _rendements.RendementParAnnee())
                    View.Ligne($"{item.Key} : {item.Value:0.##} kg/ha");
                break;
        }
    });
}
