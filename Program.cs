using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Kaustad.Loo();

        try
        {
            // Loome andmebaasi ja rakendame kõik ToodedContexti migratsioonid.
            using var db = new ToodedContext();
            db.Database.Migrate();

            // Lisame näidistooted ja tavakasutaja ainult siis, kui neid veel pole.
            TooteAlgandmed.LisaKuiPuuduvad(db);
            TooteAlgandmed.LooTestKasutajaKuiVaja(db);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Andmebaasi avamine või uuendamine ebaõnnestus:\n\n" + ex.Message +
                "\n\nKontrolli, et SQL Server LocalDB oleks paigaldatud.",
                "Andmebaasi viga",
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
            return;
        }

        // Pärast väljalogimist näitame uuesti sisselogimisakent.
        while (true)
        {
            using var login = new LoginForm();
            if (login.ShowDialog() != DialogResult.OK)
                break;

            using var peamenyy = new FormMain();
            peamenyy.ShowDialog();

            bool logiValja = peamenyy.LogiValja;
            AktiivneKasutaja.Puhasta();

            // Peamenüü akna sulgemine lõpetab programmi.
            if (!logiValja)
                break;
        }
    }
}
