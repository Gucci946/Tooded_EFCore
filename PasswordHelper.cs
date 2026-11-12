
namespace Tooded_EFCore;

public static class PasswordHelper
{
    // Teeb paroolist räsi.
    public static string Hash(string parool)
    {
        return BCrypt.Net.BCrypt.HashPassword(parool);
    }

    // Kontrollib parooli.
    public static bool Verify(string parool, string rasi)
    {
        return BCrypt.Net.BCrypt.Verify(parool, rasi);
    }
}
