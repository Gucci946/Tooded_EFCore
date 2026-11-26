
using System.Collections.Generic;
using System.Linq;

namespace Tooded_EFCore;

public class OstukorviRida
{
    public Toode Toode { get; set; } = null!;

    public int Kogus { get; set; }

    public decimal Summa =>
        decimal.Round((decimal)Toode.Hind, 2) * Kogus;

    public override string ToString() =>
        $"{Toode.Toodenimetus} – {Kogus} tk × " +
        $"{Toode.Hind:F2} € = {Summa:F2} €";
}

public static class Ostukorv
{
    // Ühine ostukorv.
    public static List<OstukorviRida> Ridad { get; } = new();

    // Ostukorvi kogusumma.
    public static decimal Kokku =>
        Ridad.Sum(r => r.Summa);

    // Toote lisamine ostukorvi.
    public static void Lisa(Toode toode, int kogus)
    {
        var olemas = Ridad.FirstOrDefault(
            r => r.Toode.Id == toode.Id);

        if (olemas != null)
        {
            olemas.Kogus += kogus;
        }
        else
        {
            Ridad.Add(new OstukorviRida
            {
                Toode = toode,
                Kogus = kogus
            });
        }
    }

    // Ostukorvi tühjendamine.
    public static void Tyhjenda()
    {
        Ridad.Clear();
    }

    // Kustutatud toote eemaldamine ostukorvist.
    public static void EemaldaToode(int toodeId)
    {
        Ridad.RemoveAll(r => r.Toode.Id == toodeId);
    }
}
