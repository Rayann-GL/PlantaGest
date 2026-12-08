using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class MainController
{
    private readonly ConsoleView _view;
    private readonly ProfilController _profil;
    private readonly BailleursController _bailleurs;
    private readonly ParcellesController _parcelles;
    private readonly CulturesController _cultures;
    private readonly DepensesController _depenses;
    private readonly RecoltesController _recoltes;
    private readonly RendementsController _rendements;

    public MainController(ConsoleView view, IAgriculteurService agriculteur, IBailleurService bailleurs,
        IParcelleService parcelles, ICultureService cultures, IDepenseService depenses,
        IRecolteService recoltes, IRendementService rendements)
    {
        _view = view;
        _profil = new ProfilController(view, agriculteur);
        _bailleurs = new BailleursController(view, bailleurs);
        _parcelles = new ParcellesController(view, parcelles);
        _cultures = new CulturesController(view, cultures);
        _depenses = new DepensesController(view, depenses);
        _recoltes = new RecoltesController(view, recoltes);
        _rendements = new RendementsController(view, rendements);
    }

    public void Executer()
    {
        while (true)
        {
            _view.Titre("PLANTAGEST");
            _view.Ligne("1. Profil exploitant");
            _view.Ligne("2. Bailleurs");
            _view.Ligne("3. Parcelles");
            _view.Ligne("4. Cultures");
            _view.Ligne("5. Dépenses");
            _view.Ligne("6. Récoltes");
            _view.Ligne("7. Rendements");
            _view.Ligne("0. Quitter");

            switch (_view.LireEntier("Choix : "))
            {
                case 1: _profil.Executer(); break;
                case 2: _bailleurs.Executer(); break;
                case 3: _parcelles.Executer(); break;
                case 4: _cultures.Executer(); break;
                case 5: _depenses.Executer(); break;
                case 6: _recoltes.Executer(); break;
                case 7: _rendements.Executer(); break;
                case 0: return;
                default: _view.Ligne("Choix invalide."); break;
            }
        }
    }
}
