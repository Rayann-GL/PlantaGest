namespace PlantaGest.Views;

public sealed class ConsoleView
{
    public void Titre(string texte)
    {
        Console.WriteLine();
        Console.WriteLine($"=== {texte} ===");
    }

    public void Ligne(string texte) => Console.WriteLine(texte);

    public string LireTexte(string invitation)
    {
        Console.Write(invitation);
        return Console.ReadLine()?.Trim() ?? "";
    }

    public TEnum LireEnum<TEnum>(string invitation) where TEnum : struct, Enum
    {
        while (true)
        {
            Console.Write(invitation);
            var saisie = Console.ReadLine()?.Trim();
            if (Enum.TryParse<TEnum>(saisie, true, out var valeur) && Enum.IsDefined(typeof(TEnum), valeur))
                return valeur;

            Console.WriteLine($"Saisie invalide. Valeurs possibles : {string.Join(", ", Enum.GetNames(typeof(TEnum)))}.");
        }
    }

    public TEnum? LireEnumOptionnel<TEnum>(string invitation) where TEnum : struct, Enum
    {
        while (true)
        {
            Console.Write(invitation);
            var saisie = Console.ReadLine()?.Trim();
            if (string.IsNullOrEmpty(saisie)) return null;
            if (Enum.TryParse<TEnum>(saisie, true, out var valeur) && Enum.IsDefined(typeof(TEnum), valeur))
                return valeur;

            Console.WriteLine($"Saisie invalide. Valeurs possibles : {string.Join(", ", Enum.GetNames(typeof(TEnum)))} ou vide.");
        }
    }

    public int LireEntier(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (int.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : veuillez entrer un nombre entier.");
        }
    }

    public double LireDouble(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (double.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : veuillez entrer un nombre.");
        }
    }

    public decimal LireDecimal(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (decimal.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : veuillez entrer un montant.");
        }
    }

    public DateTime LireDate(string invitation)
    {
        while (true)
        {
            Console.Write(invitation);
            if (DateTime.TryParse(Console.ReadLine(), out var valeur)) return valeur;
            Console.WriteLine("Saisie invalide : utilisez le format jour/mois/année.");
        }
    }

    public void Pause() { Console.WriteLine("Appuyez sur Entrée pour continuer..."); Console.ReadLine(); }
}
