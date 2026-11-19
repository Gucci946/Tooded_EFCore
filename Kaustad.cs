using System.Drawing;
using System.IO;
namespace Tooded_EFCore;

// Kõik kasutaja loodud failid asuvad kasutaja AppData kaustas,
// mitte Program Files kaustas, kuhu tavakasutajal pole kirjutusõigust.
public static class Kaustad
{
    public static readonly string Juur = Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "ToodedApp");
    public static readonly string Pildid = Path.Combine(Juur, "Images");
    public static readonly string Arved = Path.Combine(Juur, "Arved");

    public static void Loo()
    {
        Directory.CreateDirectory(Pildid);
        Directory.CreateDirectory(Arved);
    }

    // Tagastab pildist mälukoopia, et algne fail ei jääks lukku.
    public static Image? LaePilt(string? failinimi)
    {
        if (string.IsNullOrWhiteSpace(failinimi)) return null;

        string tee = Path.Combine(Pildid, Path.GetFileName(failinimi));
        if (!File.Exists(tee)) return null;

        using var ajutine = Image.FromFile(tee);
        return new Bitmap(ajutine);
    }
}
