using PlantaGest.Exceptions;
using PlantaGest.Models;
using PlantaGest.Repositories;

namespace PlantaGest.Services;

public sealed class AgriculteurService : IAgriculteurService
{
    private readonly IRepository<Agriculteur> _repository;
    public AgriculteurService(IRepository<Agriculteur> repository) => _repository = repository;

    public Agriculteur Creer(Agriculteur agriculteur)
    {
        if (_repository.GetAll().Count > 0)
            throw new AgriculteurDejaExistantException("Un seul profil d'agriculteur est autorisé.");
        agriculteur.DateInscription = DateTime.Now;
        return _repository.Add(agriculteur);
    }

    public Agriculteur Obtenir() => _repository.GetAll().FirstOrDefault()
        ?? throw new CasEntiteIntrouvableException("Aucun profil d'agriculteur n'a été créé.");

    public Agriculteur Modifier(Agriculteur agriculteur)
    {
        if (_repository.Update(agriculteur)) return agriculteur;
        throw new CasEntiteIntrouvableException("Profil d'agriculteur introuvable.");
    }
}

public sealed class BailleurService : IBailleurService
{
    private readonly IRepository<Bailleur> _repository;
    private readonly IRepository<Parcelle> _parcelles;

    public BailleurService(IRepository<Bailleur> repository, IRepository<Parcelle> parcelles)
    {
        _repository = repository;
        _parcelles = parcelles;
    }

    public Bailleur Ajouter(Bailleur bailleur)
    {
        if (string.IsNullOrWhiteSpace(bailleur.Nom)) throw new ArgumentException("Le nom du bailleur est obligatoire.");
        return _repository.Add(bailleur);
    }

    public Bailleur Obtenir(int id) => _repository.GetById(id)
        ?? throw new CasEntiteIntrouvableException("Bailleur introuvable.");

    public IReadOnlyList<Bailleur> ObtenirTous() => _repository.GetAll();
    public IReadOnlyList<Bailleur> Rechercher(string nom) =>
        _repository.GetAll().Where(b => b.Nom.Contains(nom, StringComparison.OrdinalIgnoreCase)).ToList();

    public Bailleur Modifier(Bailleur bailleur)
    {
        if (_repository.Update(bailleur)) return bailleur;
        throw new CasEntiteIntrouvableException("Bailleur introuvable.");
    }

    public IReadOnlyList<Parcelle> ObtenirParcelles(int id)
    {
        Obtenir(id);
        return _parcelles.GetAll().Where(p => p.BailleurId == id).ToList();
    }

    public decimal ObtenirTotalLoyers(int id)
    {
        Obtenir(id);
        return _parcelles.GetAll().Where(p => p.BailleurId == id).Sum(p => p.CoutLocation);
    }

    public void Supprimer(int id)
    {
        Obtenir(id);
        if (_parcelles.GetAll().Any(p => p.BailleurId == id))
            throw new SuppressionImpossibleException("Le bailleur possède des parcelles louées.");
        if (!_repository.Delete(id)) throw new SuppressionImpossibleException("Impossible de supprimer le bailleur.");
    }
}

public sealed class ParcelleService : IParcelleService
{
    private readonly IRepository<Parcelle> _repository;
    private readonly IRepository<Culture> _cultures;
    private readonly IRepository<Bailleur> _bailleurs;

    public ParcelleService(IRepository<Parcelle> repository, IRepository<Culture> cultures, IRepository<Bailleur> bailleurs)
    {
        _repository = repository;
        _cultures = cultures;
        _bailleurs = bailleurs;
    }

    public Parcelle Ajouter(Parcelle parcelle)
    {
        if (parcelle.SuperficieHa <= 0) throw new SuperficieInvalideException("La superficie doit être strictement positive.");
        if (parcelle.Statut == StatutParcelle.Louee)
        {
            if (parcelle.BailleurId is null) throw new BailleurRequisException("Une parcelle louée doit avoir un bailleur.");
            if (_bailleurs.GetById(parcelle.BailleurId.Value) is null) throw new CasEntiteIntrouvableException("Bailleur introuvable.");
            if (parcelle.CoutLocation <= 0) throw new MontantInvalideException("Le coût de location doit être strictement positif.");
        }
        else parcelle.BailleurId = null;
        return _repository.Add(parcelle);
    }

    public IReadOnlyList<Parcelle> ObtenirToutes() => _repository.GetAll();
    public IReadOnlyList<Parcelle> Rechercher(string texte) => _repository.GetAll()
        .Where(p => p.Nom.Contains(texte, StringComparison.OrdinalIgnoreCase) || p.Localisation.Contains(texte, StringComparison.OrdinalIgnoreCase)).ToList();
    public IReadOnlyList<Parcelle> Filtrer(StatutParcelle statut) => _repository.GetAll().Where(p => p.Statut == statut).ToList();

    public Parcelle Modifier(Parcelle parcelle)
    {
        if (parcelle.SuperficieHa <= 0) throw new SuperficieInvalideException("La superficie doit être strictement positive.");
        if (parcelle.Statut == StatutParcelle.Louee)
        {
            if (parcelle.BailleurId is null) throw new BailleurRequisException("Une parcelle louée requiert un bailleur.");
            if (_bailleurs.GetById(parcelle.BailleurId.Value) is null) throw new CasEntiteIntrouvableException("Bailleur introuvable.");
            if (parcelle.CoutLocation <= 0) throw new MontantInvalideException("Une parcelle louée requiert un coût positif.");
        }
        else
        {
            parcelle.BailleurId = null;
            parcelle.CoutLocation = 0;
        }
        if (_cultures.GetAll().Where(c => c.ParcelleId == parcelle.Id && c.Statut == StatutCulture.EnCours).Sum(c => c.SuperficieOccupeeHa) > parcelle.SuperficieHa)
            throw new SuperficieInvalideException("Les cultures dépassent la nouvelle superficie de la parcelle.");
        if (!_repository.Update(parcelle)) throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        return parcelle;
    }

    public void Supprimer(int id)
    {
        if (_repository.GetById(id) is null) throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        if (_cultures.GetAll().Any(c => c.ParcelleId == id)) throw new SuppressionImpossibleException("La parcelle possède encore des cultures.");
        _repository.Delete(id);
    }

    public double SurfaceDisponible(int id)
    {
        var parcelle = _repository.GetById(id) ?? throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        var occupee = _cultures.GetAll().Where(c => c.ParcelleId == id && c.Statut == StatutCulture.EnCours).Sum(c => c.SuperficieOccupeeHa);
        return Math.Max(0, parcelle.SuperficieHa - occupee);
    }
}

public sealed class CultureService : ICultureService
{
    private readonly IRepository<Culture> _repository;
    private readonly IRepository<Parcelle> _parcelles;
    private readonly IRepository<Depense> _depenses;
    private readonly IRepository<Recolte> _recoltes;

    public CultureService(IRepository<Culture> repository, IRepository<Parcelle> parcelles, IRepository<Depense> depenses, IRepository<Recolte> recoltes)
    {
        _repository = repository;
        _parcelles = parcelles;
        _depenses = depenses;
        _recoltes = recoltes;
    }

    public Culture Obtenir(int id) => _repository.GetById(id)
        ?? throw new CasEntiteIntrouvableException("Culture introuvable.");

    public Culture Ajouter(Culture culture)
    {
        var parcelle = _parcelles.GetById(culture.ParcelleId) ?? throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        if (culture.SuperficieOccupeeHa <= 0) throw new SuperficieInvalideException("La superficie occupée doit être positive.");
        if (culture.CycleJours <= 0) throw new DateInvalideException("Le cycle doit contenir au moins un jour.");
        var occupee = _repository.GetAll().Where(c => c.ParcelleId == culture.ParcelleId && c.Statut == StatutCulture.EnCours).Sum(c => c.SuperficieOccupeeHa);
        if (occupee + culture.SuperficieOccupeeHa > parcelle.SuperficieHa)
            throw new SuperficieInvalideException("La somme des surfaces dépasse la superficie de la parcelle.");
        return _repository.Add(culture);
    }

    public IReadOnlyList<Culture> ObtenirToutes() => _repository.GetAll();
    public IReadOnlyList<Culture> Rechercher(string? texte = null, int? parcelleId = null) => _repository.GetAll()
        .Where(c => (string.IsNullOrWhiteSpace(texte) || c.Nom.Contains(texte, StringComparison.OrdinalIgnoreCase))
            && (!parcelleId.HasValue || c.ParcelleId == parcelleId.Value)).ToList();

    public Culture Modifier(Culture culture)
    {
        Obtenir(culture.Id);
        var parcelle = _parcelles.GetById(culture.ParcelleId) ?? throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        if (culture.SuperficieOccupeeHa <= 0) throw new SuperficieInvalideException("La superficie occupée doit être positive.");
        if (culture.CycleJours <= 0) throw new DateInvalideException("Le cycle doit contenir au moins un jour.");
        var occupee = _repository.GetAll()
            .Where(c => c.ParcelleId == culture.ParcelleId && c.Statut == StatutCulture.EnCours && c.Id != culture.Id)
            .Sum(c => c.SuperficieOccupeeHa);
        if (occupee + culture.SuperficieOccupeeHa > parcelle.SuperficieHa)
            throw new SuperficieInvalideException("La modification dépasse la superficie de la parcelle.");
        if (!_repository.Update(culture)) throw new CasEntiteIntrouvableException("Culture introuvable.");
        return culture;
    }

    public void Supprimer(int id)
    {
        var culture = _repository.GetById(id) ?? throw new CasEntiteIntrouvableException("Culture introuvable.");
        if (_depenses.GetAll().Any(d => d.CultureId == id) || _recoltes.GetAll().Any(r => r.CultureId == id))
        {
            culture.Statut = StatutCulture.Abandonnee;
            _repository.Update(culture);
            throw new SuppressionImpossibleException("La culture possède des dépenses ou récoltes ; elle a été passée au statut Abandonnée.");
        }
        _repository.Delete(id);
    }

    public IReadOnlyList<Culture> PretesARecolter()
    {
        var aujourdHui = DateTime.Today;
        var limite = aujourdHui.AddDays(7);
        return _repository.GetAll()
            .Where(c => c.Statut == StatutCulture.EnCours
                && c.DateRecoltePrevue.Date >= aujourdHui
                && c.DateRecoltePrevue.Date <= limite)
            .ToList();
    }
}

public sealed class DepenseService : IDepenseService
{
    private readonly IRepository<Depense> _repository;
    private readonly IRepository<Culture> _cultures;

    public DepenseService(IRepository<Depense> repository, IRepository<Culture> cultures)
    {
        _repository = repository;
        _cultures = cultures;
    }

    public Depense Ajouter(Depense depense)
    {
        if (_cultures.GetById(depense.CultureId) is null) throw new CasEntiteIntrouvableException("Culture introuvable.");
        if (depense.Montant <= 0) throw new MontantInvalideException("Le montant doit être strictement positif.");
        return _repository.Add(depense);
    }

    public IReadOnlyList<Depense> ObtenirToutes() => _repository.GetAll();
    public IReadOnlyList<Depense> Rechercher(int? cultureId = null, CategorieDepense? categorie = null, DateTime? debut = null, DateTime? fin = null) =>
        _repository.GetAll().Where(d => (!cultureId.HasValue || d.CultureId == cultureId.Value)
            && (!categorie.HasValue || d.Categorie == categorie.Value)
            && (!debut.HasValue || d.Date >= debut.Value)
            && (!fin.HasValue || d.Date <= fin.Value)).ToList();

    public void Supprimer(int id)
    {
        if (!_repository.Delete(id)) throw new CasEntiteIntrouvableException("Dépense introuvable.");
    }

    public decimal TotalCulture(int cultureId) => _repository.GetAll().Where(d => d.CultureId == cultureId).Sum(d => d.Montant);
    public decimal TotalCategorie(CategorieDepense categorie) => _repository.GetAll().Where(d => d.Categorie == categorie).Sum(d => d.Montant);
    public IReadOnlyDictionary<CategorieDepense, decimal> TotauxParCategorie() => _repository.GetAll()
        .GroupBy(d => d.Categorie)
        .ToDictionary(g => g.Key, g => g.Sum(d => d.Montant));
}

public sealed class RecolteService : IRecolteService
{
    private readonly IRepository<Recolte> _repository;
    private readonly IRepository<Culture> _cultures;

    public RecolteService(IRepository<Recolte> repository, IRepository<Culture> cultures)
    {
        _repository = repository;
        _cultures = cultures;
    }

    public Recolte Ajouter(Recolte recolte)
    {
        var culture = _cultures.GetById(recolte.CultureId) ?? throw new CasEntiteIntrouvableException("Culture introuvable.");
        if (recolte.QuantiteKg <= 0) throw new QuantiteInvalideException("La quantité doit être strictement positive.");
        if (recolte.Date < culture.DateSemis) throw new DateInvalideException("La récolte ne peut précéder la date de semis.");
        return _repository.Add(recolte);
    }

    public IReadOnlyList<Recolte> ObtenirToutes() => _repository.GetAll();
    public IReadOnlyList<Recolte> Rechercher(int? cultureId = null, DateTime? debut = null, DateTime? fin = null) =>
        _repository.GetAll().Where(r => (!cultureId.HasValue || r.CultureId == cultureId.Value)
            && (!debut.HasValue || r.Date >= debut.Value)
            && (!fin.HasValue || r.Date <= fin.Value)).ToList();

    public void Supprimer(int id)
    {
        if (!_repository.Delete(id)) throw new CasEntiteIntrouvableException("Récolte introuvable.");
    }
}

public sealed class RendementService : IRendementService
{
    private readonly IRepository<Culture> _cultures;
    private readonly IRepository<Parcelle> _parcelles;
    private readonly IRepository<Recolte> _recoltes;

    public RendementService(IRepository<Culture> cultures, IRepository<Parcelle> parcelles, IRepository<Recolte> recoltes)
    {
        _cultures = cultures;
        _parcelles = parcelles;
        _recoltes = recoltes;
    }

    public double RendementCulture(int cultureId)
    {
        var culture = _cultures.GetById(cultureId) ?? throw new CasEntiteIntrouvableException("Culture introuvable.");
        var total = _recoltes.GetAll().Where(r => r.CultureId == cultureId).Sum(r => r.QuantiteKg);
        return culture.SuperficieOccupeeHa <= 0 ? 0 : total / culture.SuperficieOccupeeHa;
    }

    public double RendementParcelle(int parcelleId)
    {
        if (_parcelles.GetById(parcelleId) is null) throw new CasEntiteIntrouvableException("Parcelle introuvable.");
        var cultures = _cultures.GetAll().Where(c => c.ParcelleId == parcelleId).ToList();
        var superficie = cultures.Sum(c => c.SuperficieOccupeeHa);
        var ids = cultures.Select(c => c.Id).ToHashSet();
        var total = _recoltes.GetAll().Where(r => ids.Contains(r.CultureId)).Sum(r => r.QuantiteKg);
        return superficie <= 0 ? 0 : total / superficie;
    }

    public IReadOnlyDictionary<string, double> RendementMoyenParType()
    {
        return _cultures.GetAll().GroupBy(c => c.Nom, StringComparer.OrdinalIgnoreCase).ToDictionary(
            g => g.Key,
            g =>
            {
                var ids = g.Select(c => c.Id).ToHashSet();
                var superficie = g.Sum(c => c.SuperficieOccupeeHa);
                var total = _recoltes.GetAll().Where(r => ids.Contains(r.CultureId)).Sum(r => r.QuantiteKg);
                return superficie <= 0 ? 0 : total / superficie;
            }, StringComparer.OrdinalIgnoreCase);
    }

    public IReadOnlyList<(Culture Culture, double Rendement)> ClassementCultures() => _cultures.GetAll()
        .Select(c => (Culture: c, Rendement: RendementCulture(c.Id)))
        .OrderByDescending(x => x.Rendement).ToList();

    public IReadOnlyList<(Parcelle Parcelle, double Rendement)> ClassementParcelles() => _parcelles.GetAll()
        .Select(p => (Parcelle: p, Rendement: RendementParcelle(p.Id)))
        .OrderByDescending(x => x.Rendement).ToList();

    public IReadOnlyDictionary<int, double> RendementParAnnee() => _recoltes.GetAll()
        .GroupBy(r => r.Date.Year)
        .ToDictionary(g => g.Key, g =>
        {
            var ids = g.Select(r => r.CultureId).Distinct().ToHashSet();
            var superficie = _cultures.GetAll().Where(c => ids.Contains(c.Id)).Sum(c => c.SuperficieOccupeeHa);
            var total = g.Sum(r => r.QuantiteKg);
            return superficie <= 0 ? 0 : total / superficie;
        });
}
