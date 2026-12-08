namespace PlantaGest.Models;

public enum StatutParcelle { Propre, Louee }
public enum StatutCulture { EnCours, Recoltee, Abandonnee }
public enum CategorieDepense { Semence, Sarclage, Traitement, Engrais, MainOeuvre, Transport, Autre }

public class Agriculteur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Prenom { get; set; } = "";
    public string Telephone { get; set; } = "";
    public string Localite { get; set; } = "";
    public DateTime DateInscription { get; set; }
}

public class Bailleur
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public string Telephone { get; set; } = "";
}

public class Parcelle
{
    public int Id { get; set; }
    public string Nom { get; set; } = "";
    public double SuperficieHa { get; set; }
    public string Localisation { get; set; } = "";
    public StatutParcelle Statut { get; set; }
    public decimal CoutLocation { get; set; }
    public int AgriculteurId { get; set; }
    public int? BailleurId { get; set; }
}

public class Culture
{
    public int Id { get; set; }
    public int ParcelleId { get; set; }
    public string Nom { get; set; } = "";
    public double SuperficieOccupeeHa { get; set; }
    public DateTime DateSemis { get; set; }
    public int CycleJours { get; set; }
    public StatutCulture Statut { get; set; } = StatutCulture.EnCours;
    public DateTime DateRecoltePrevue => DateSemis.AddDays(CycleJours);
}

public class Depense
{
    public int Id { get; set; }
    public int CultureId { get; set; }
    public CategorieDepense Categorie { get; set; }
    public string Description { get; set; } = "";
    public decimal Montant { get; set; }
    public DateTime Date { get; set; }
}

public class Recolte
{
    public int Id { get; set; }
    public int CultureId { get; set; }
    public DateTime Date { get; set; }
    public double QuantiteKg { get; set; }
}
