using System.Collections.Generic;
using System.Linq;
namespace Tooded_EFCore;

public class OstukorviRida
{
    public Toode Toode { get; set; } = null!;
    public int Kogus { get; set; }
    public decimal Summa => Toode.Hind * Kogus;

    public override string ToString() =>
        $"{Toode.Toodenimetus} – {Kogus} tk × {Toode.Hind:F2} € = {Summa:F2} €";
}

// static tähendab, et kogu rakenduses kasutatakse ühte ühist ostukorvi.
public static class Ostukorv
{
    public static List<OstukorviRida> Ridad { get; } = new();
    public static decimal Kokku => Ridad.Sum(r => r.Summa);

    public static bool Lisa(Toode toode, int kogus, out string teade)
    {
        if (kogus < 1)
        {
            teade = "Vali koguseks vähemalt 1.";
            return false;
        }

        var olemas = Ridad.FirstOrDefault(r => r.Toode.Id == toode.Id);
        int korvisJuba = olemas?.Kogus ?? 0;

        if (korvisJuba + kogus > toode.Kogus)
        {
            teade = $"Laos on ainult {toode.Kogus} tk. Ostukorvis on sellest juba {korvisJuba} tk.";
            return false;
        }

        if (olemas != null)
        {
            olemas.Toode = toode; // kasutame värskeid hinna ja laoseisu andmeid
            olemas.Kogus += kogus;
        }
        else
        {
            Ridad.Add(new OstukorviRida { Toode = toode, Kogus = kogus });
        }

        teade = $"{toode.Toodenimetus} lisati ostukorvi.";
        return true;
    }

    public static void EemaldaToode(int toodeId) =>
        Ridad.RemoveAll(r => r.Toode.Id == toodeId);

    public static void Tyhjenda() => Ridad.Clear();
}
