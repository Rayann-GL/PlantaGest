using PlantaGest.Views;

namespace PlantaGest.Controllers;

public abstract class ConsoleModuleController
{
    protected ConsoleView View { get; }

    protected ConsoleModuleController(ConsoleView view) => View = view;

    protected void Gerer(Action action)
    {
        try { action(); }
        catch (Exception ex) { View.Ligne("Erreur : " + ex.Message); }
    }
}
