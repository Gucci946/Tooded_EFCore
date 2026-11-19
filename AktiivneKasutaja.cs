namespace Tooded_EFCore;

// Sisseloginud kasutaja info, mida saavad kasutada kõik vormid.
public static class AktiivneKasutaja
{
    public static string Nimi { get; set; } = "";
    public static string Email { get; set; } = "";
    public static string Roll { get; set; } = "";
    public static bool OnAdmin => Roll == "admin";
}
