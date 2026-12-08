using Microsoft.AspNetCore.Builder;
using PlantaGest.Api;
using PlantaGest.Controllers;
using PlantaGest.Models;
using PlantaGest.Repositories;
using PlantaGest.Services;
using PlantaGest.Views;

var builder = WebApplication.CreateBuilder(args);

var agriculteurs = new InMemoryRepository<Agriculteur>();
var bailleurs = new InMemoryRepository<Bailleur>();
var parcelles = new InMemoryRepository<Parcelle>();
var cultures = new InMemoryRepository<Culture>();
var depenses = new InMemoryRepository<Depense>();
var recoltes = new InMemoryRepository<Recolte>();

var agriculteurService = new AgriculteurService(agriculteurs);
var bailleurService = new BailleurService(bailleurs, parcelles);
var parcelleService = new ParcelleService(parcelles, cultures, bailleurs);
var cultureService = new CultureService(cultures, parcelles, depenses, recoltes);
var depenseService = new DepenseService(depenses, cultures);
var recolteService = new RecolteService(recoltes, cultures);
var rendementService = new RendementService(cultures, parcelles, recoltes);

// Chargement des données de démonstration.
agriculteurService.Creer(new Agriculteur { Nom = "Konan", Prenom = "Yao", Telephone = "0700000000", Localite = "Yamoussoukro" });

var b1 = bailleurService.Ajouter(new Bailleur { Nom = "Famille Traoré", Telephone = "0101020304" });
var b2 = bailleurService.Ajouter(new Bailleur { Nom = "Société Koffi", Telephone = "0708091011" });

var p1 = parcelleService.Ajouter(new Parcelle { Nom = "Nord", SuperficieHa = 3.5, Localisation = "Bouaké", Statut = StatutParcelle.Propre, AgriculteurId = 1 });
var p2 = parcelleService.Ajouter(new Parcelle { Nom = "Sud", SuperficieHa = 5, Localisation = "Korhogo", Statut = StatutParcelle.Louee, CoutLocation = 750000, BailleurId = b1.Id, AgriculteurId = 1 });
var p3 = parcelleService.Ajouter(new Parcelle { Nom = "Est", SuperficieHa = 4, Localisation = "Bondoukou", Statut = StatutParcelle.Louee, CoutLocation = 480000, BailleurId = b2.Id, AgriculteurId = 1 });
var p4 = parcelleService.Ajouter(new Parcelle { Nom = "Ouest", SuperficieHa = 2.5, Localisation = "Daloa", Statut = StatutParcelle.Propre, AgriculteurId = 1 });

var c1 = cultureService.Ajouter(new Culture { ParcelleId = p1.Id, Nom = "Maïs", SuperficieOccupeeHa = 2, DateSemis = DateTime.Today.AddDays(-60), CycleJours = 110 });
var c2 = cultureService.Ajouter(new Culture { ParcelleId = p2.Id, Nom = "Manioc", SuperficieOccupeeHa = 3, DateSemis = DateTime.Today.AddDays(-30), CycleJours = 300 });
var c3 = cultureService.Ajouter(new Culture { ParcelleId = p2.Id, Nom = "Cacao", SuperficieOccupeeHa = 1.5, DateSemis = DateTime.Today.AddDays(-365), CycleJours = 730 });
var c4 = cultureService.Ajouter(new Culture { ParcelleId = p3.Id, Nom = "Riz", SuperficieOccupeeHa = 3, DateSemis = DateTime.Today.AddDays(-90), CycleJours = 120 });
var c5 = cultureService.Ajouter(new Culture { ParcelleId = p3.Id, Nom = "Maïs", SuperficieOccupeeHa = 0.8, DateSemis = DateTime.Today.AddDays(-20), CycleJours = 100 });
var c6 = cultureService.Ajouter(new Culture { ParcelleId = p4.Id, Nom = "Igname", SuperficieOccupeeHa = 2, DateSemis = DateTime.Today.AddDays(-45), CycleJours = 240 });

var demoDepenses = new[]
{
    new Depense { CultureId = c1.Id, Categorie = CategorieDepense.Semence, Description = "Semences améliorées", Montant = 125000, Date = DateTime.Today.AddDays(-55) },
    new Depense { CultureId = c1.Id, Categorie = CategorieDepense.Engrais, Description = "Engrais NPK", Montant = 90000, Date = DateTime.Today.AddDays(-40) },
    new Depense { CultureId = c1.Id, Categorie = CategorieDepense.MainOeuvre, Description = "Plantation", Montant = 60000, Date = DateTime.Today.AddDays(-58) },
    new Depense { CultureId = c2.Id, Categorie = CategorieDepense.Semence, Description = "Boutures de manioc", Montant = 95000, Date = DateTime.Today.AddDays(-28) },
    new Depense { CultureId = c2.Id, Categorie = CategorieDepense.Sarclage, Description = "Premier sarclage", Montant = 45000, Date = DateTime.Today.AddDays(-15) },
    new Depense { CultureId = c2.Id, Categorie = CategorieDepense.Transport, Description = "Transport des boutures", Montant = 35000, Date = DateTime.Today.AddDays(-29) },
    new Depense { CultureId = c3.Id, Categorie = CategorieDepense.Engrais, Description = "Fertilisation cacao", Montant = 180000, Date = DateTime.Today.AddDays(-300) },
    new Depense { CultureId = c3.Id, Categorie = CategorieDepense.Traitement, Description = "Traitement sanitaire", Montant = 110000, Date = DateTime.Today.AddDays(-120) },
    new Depense { CultureId = c4.Id, Categorie = CategorieDepense.Semence, Description = "Semences de riz", Montant = 140000, Date = DateTime.Today.AddDays(-88) },
    new Depense { CultureId = c4.Id, Categorie = CategorieDepense.Engrais, Description = "Engrais riz", Montant = 130000, Date = DateTime.Today.AddDays(-70) },
    new Depense { CultureId = c4.Id, Categorie = CategorieDepense.MainOeuvre, Description = "Installation des rizières", Montant = 200000, Date = DateTime.Today.AddDays(-85) },
    new Depense { CultureId = c5.Id, Categorie = CategorieDepense.Semence, Description = "Semences maïs", Montant = 70000, Date = DateTime.Today.AddDays(-18) },
    new Depense { CultureId = c5.Id, Categorie = CategorieDepense.Traitement, Description = "Traitement des plants", Montant = 55000, Date = DateTime.Today.AddDays(-10) },
    new Depense { CultureId = c6.Id, Categorie = CategorieDepense.Semence, Description = "Plantons d'igname", Montant = 85000, Date = DateTime.Today.AddDays(-43) },
    new Depense { CultureId = c6.Id, Categorie = CategorieDepense.MainOeuvre, Description = "Buttage", Montant = 75000, Date = DateTime.Today.AddDays(-20) }
};
foreach (var depense in demoDepenses) depenseService.Ajouter(depense);

recolteService.Ajouter(new Recolte { CultureId = c1.Id, Date = DateTime.Today.AddDays(-5), QuantiteKg = 6200 });
recolteService.Ajouter(new Recolte { CultureId = c2.Id, Date = DateTime.Today, QuantiteKg = 7800 });
recolteService.Ajouter(new Recolte { CultureId = c3.Id, Date = DateTime.Today.AddDays(-120), QuantiteKg = 4200 });
recolteService.Ajouter(new Recolte { CultureId = c4.Id, Date = DateTime.Today.AddDays(-10), QuantiteKg = 9600 });
recolteService.Ajouter(new Recolte { CultureId = c5.Id, Date = DateTime.Today.AddDays(-2), QuantiteKg = 2100 });
recolteService.Ajouter(new Recolte { CultureId = c6.Id, Date = DateTime.Today.AddDays(-20), QuantiteKg = 5400 });

var app = builder.Build();
app.Urls.Add("http://localhost:5080");
app.MapPlantaGestEndpoints(agriculteurService, bailleurService, parcelleService, cultureService,
    depenseService, recolteService, rendementService);

var apiTask = app.RunAsync();

Console.WriteLine("PlantaGest démarre...");
Console.WriteLine("API disponible sur http://localhost:5080");

var controller = new MainController(new ConsoleView(), agriculteurService, bailleurService,
    parcelleService, cultureService, depenseService, recolteService, rendementService);
controller.Executer();

await app.StopAsync();
await apiTask;
