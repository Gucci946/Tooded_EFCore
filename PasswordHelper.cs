namespace Tooded_EFCore;

public static class PasswordHelper
{
    // Salvestame ainult BCrypt-räsi, mitte kasutaja algset parooli.
    public static string Hash(string parool) => BCrypt.Net.BCrypt.HashPassword(parool);

    // Võrdleb sisestatud parooli salvestatud räsiga.
    public static bool Verify(string parool, string rasi) => BCrypt.Net.BCrypt.Verify(parool, rasi);
}
