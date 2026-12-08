using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Services;
using PlantaGest.Views;

namespace PlantaGest.Controllers;

public sealed class ProfilController : ConsoleModuleController
{
    private readonly IAgriculteurService _agriculteur;

    public ProfilController(ConsoleView view, IAgriculteurService agriculteur) : base(view) =>
        _agriculteur = agriculteur;

    public void Executer() => Gerer(() =>
    {
        try
        {
            var agriculteur = _agriculteur.Obtenir();
            View.Titre("Profil exploitant");
            View.Ligne($"{agriculteur.Prenom} {agriculteur.Nom} - {agriculteur.Telephone} - {agriculteur.Localite}");
            if (View.LireTexte("Modifier ? (o/n) : ").ToLowerInvariant() == "o")
            {
                agriculteur.Nom = View.LireTexte("Nom : ");
                agriculteur.Prenom = View.LireTexte("Prénom : ");
                agriculteur.Telephone = View.LireTexte("Téléphone : ");
                agriculteur.Localite = View.LireTexte("Localité : ");
                _agriculteur.Modifier(agriculteur);
            }
        }
        catch (CasEntiteIntrouvableException)
        {
            _agriculteur.Creer(new Agriculteur
            {
                Nom = View.LireTexte("Nom : "),
                Prenom = View.LireTexte("Prénom : "),
                Telephone = View.LireTexte("Téléphone : "),
                Localite = View.LireTexte("Localité : ")
            });
        }
    });
}
