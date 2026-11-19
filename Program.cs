using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        try
        {
            Kaustad.Loo();

            // Rakendab kõik olemasolevad migratsioonid ja loob vajadusel andmebaasi.
            using (var db = new ToodedContext())
            {
                db.Database.Migrate();
                LooAlgkasutajad(db);
            }

            Application.Run(new LoginForm());
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Rakenduse käivitamine ebaõnnestus. Kontrolli, kas SQL Server LocalDB on arvutisse paigaldatud.\n\n" + ex.Message,
                "Andmebaasi viga", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // Loome algkasutajad ainult siis, kui kasutajate tabel on tühi.
    private static void LooAlgkasutajad(ToodedContext db)
    {
        if (db.Kasutajad.Any()) return;

        db.Kasutajad.AddRange(
            new Kasutaja
            {
                Nimi = "Admin",
                Email = "admin@admin.ee",
                ParoolHash = PasswordHelper.Hash("admin123"),
                Roll = "admin"
            },
            new Kasutaja
            {
                Nimi = "Kasutaja",
                Email = "kasutaja@pood.ee",
                ParoolHash = PasswordHelper.Hash("kasutaja123"),
                Roll = "kasutaja"
            });

        db.SaveChanges();
    }
}
