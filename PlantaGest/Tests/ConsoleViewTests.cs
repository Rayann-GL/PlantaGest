using PlantaGest.Models;
using PlantaGest.Views;
using Xunit;

namespace PlantaGest.Tests;

public sealed class ConsoleViewTests
{
    [Fact]
    public void LireEnum_RedemandeLaSaisieQuandLaValeurEstInvalide()
    {
        var entreePrecedente = Console.In;
        var sortiePrecedente = Console.Out;
        using var entree = new StringReader("invalide\nLouee\n");
        using var sortie = new StringWriter();

        try
        {
            Console.SetIn(entree);
            Console.SetOut(sortie);

            var resultat = new ConsoleView().LireEnum<StatutParcelle>("Statut : ");

            Assert.Equal(StatutParcelle.Louee, resultat);
            Assert.Contains("Saisie invalide", sortie.ToString());
        }
        finally
        {
            Console.SetIn(entreePrecedente);
            Console.SetOut(sortiePrecedente);
        }
    }
}
