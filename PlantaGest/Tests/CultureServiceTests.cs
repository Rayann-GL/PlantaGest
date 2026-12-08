using PlantaGest.Models;
using PlantaGest.Repositories;
using PlantaGest.Services;
using Xunit;

namespace PlantaGest.Tests;

public sealed class CultureServiceTests
{
    [Fact]
    public void PretesARecolter_OnlyReturnsCulturesDueWithinNextSevenDays()
    {
        var cultureRepository = new InMemoryRepository<Culture>();
        var parcelleRepository = new InMemoryRepository<Parcelle>();
        var parcelle = parcelleRepository.Add(new Parcelle { SuperficieHa = 10 });
        var service = new CultureService(
            cultureRepository,
            parcelleRepository,
            new InMemoryRepository<Depense>(),
            new InMemoryRepository<Recolte>());
        var today = DateTime.Today;

        service.Ajouter(new Culture
        {
            ParcelleId = parcelle.Id,
            Nom = "En retard",
            SuperficieOccupeeHa = 1,
            DateSemis = today.AddDays(-2),
            CycleJours = 1
        });
        var dueToday = service.Ajouter(new Culture
        {
            ParcelleId = parcelle.Id,
            Nom = "Aujourd'hui",
            SuperficieOccupeeHa = 1,
            DateSemis = today.AddDays(-1),
            CycleJours = 1
        });
        var dueInSevenDays = service.Ajouter(new Culture
        {
            ParcelleId = parcelle.Id,
            Nom = "Dans sept jours",
            SuperficieOccupeeHa = 1,
            DateSemis = today,
            CycleJours = 7
        });
        service.Ajouter(new Culture
        {
            ParcelleId = parcelle.Id,
            Nom = "Trop tard",
            SuperficieOccupeeHa = 1,
            DateSemis = today,
            CycleJours = 8
        });

        var result = service.PretesARecolter();

        Assert.Equal(new[] { dueToday.Id, dueInSevenDays.Id }, result.Select(c => c.Id));
    }

    [Fact]
    public void Rechercher_CanFilterByParcelleWithoutAName()
    {
        var cultureRepository = new InMemoryRepository<Culture>();
        var parcelleRepository = new InMemoryRepository<Parcelle>();
        var parcelleA = parcelleRepository.Add(new Parcelle { SuperficieHa = 5 });
        var parcelleB = parcelleRepository.Add(new Parcelle { SuperficieHa = 5 });
        var service = new CultureService(
            cultureRepository,
            parcelleRepository,
            new InMemoryRepository<Depense>(),
            new InMemoryRepository<Recolte>());

        service.Ajouter(new Culture { ParcelleId = parcelleA.Id, Nom = "Maïs", SuperficieOccupeeHa = 1, DateSemis = DateTime.Today, CycleJours = 90 });
        service.Ajouter(new Culture { ParcelleId = parcelleA.Id, Nom = "Manioc", SuperficieOccupeeHa = 1, DateSemis = DateTime.Today, CycleJours = 90 });
        service.Ajouter(new Culture { ParcelleId = parcelleB.Id, Nom = "Cacao", SuperficieOccupeeHa = 1, DateSemis = DateTime.Today, CycleJours = 90 });

        var result = service.Rechercher(parcelleId: parcelleA.Id);

        Assert.Equal(new[] { "Maïs", "Manioc" }, result.Select(c => c.Nom));
    }
}
