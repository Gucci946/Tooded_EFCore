namespace Tooded_EFCore;

public static class AktiivneKasutaja
{
    public static int Id { get; private set; }

    public static string Nimi { get; private set; } = "";

    public static string Email { get; private set; } = "";

    public static string Roll { get; private set; } = "";

    public static bool OnAdmin =>
        string.Equals(Roll, "admin", StringComparison.OrdinalIgnoreCase);

    public static void Sea(Kasutaja kasutaja)
    {
        Id = kasutaja.Id;
        Nimi = kasutaja.Nimi;
        Email = kasutaja.Email;
        Roll = kasutaja.Roll;
    }

    public static void Puhasta()
    {
        Id = 0;
        Nimi = "";
        Email = "";
        Roll = "";
    }
}
