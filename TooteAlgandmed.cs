using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Tooded_EFCore;

/// <summary>
/// Lisab rakenduse esmakordsel käivitamisel näidistooted.
/// Olemasolevaid tooteid ei kustutata ega kirjutata üle.
/// </summary>
public static class TooteAlgandmed
{
    private static List<Toode> Naidistooted() => new()
    {
        // Joogid
        new Toode { Toodenimetus = "Allikavesi 0,5 l", Kogus = 30, Hind = 0.59f, Pilt = "vesi_05l.png", KategooriaId = 1 },
        new Toode { Toodenimetus = "Apelsinimahl 1 l", Kogus = 18, Hind = 1.89f, Pilt = "apelsinimahl_1l.png", KategooriaId = 1 },
        new Toode { Toodenimetus = "Piim 1 l", Kogus = 25, Hind = 1.15f, Pilt = "piim_1l.png", KategooriaId = 1 },
        new Toode { Toodenimetus = "Õunamahl 1 l", Kogus = 16, Hind = 1.69f, Pilt = "oumahl_1l.png", KategooriaId = 1 },
        new Toode { Toodenimetus = "Jahvatatud kohv 250 g", Kogus = 12, Hind = 4.99f, Pilt = "kohv_250g.png", KategooriaId = 1 },

        // Puu- ja köögiviljad
        new Toode { Toodenimetus = "Banaan 1 kg", Kogus = 20, Hind = 1.79f, Pilt = "banaan_1kg.png", KategooriaId = 2 },
        new Toode { Toodenimetus = "Õun 1 kg", Kogus = 24, Hind = 1.99f, Pilt = "oun_1kg.png", KategooriaId = 2 },
        new Toode { Toodenimetus = "Tomat 1 kg", Kogus = 15, Hind = 2.49f, Pilt = "tomat_1kg.png", KategooriaId = 2 },
        new Toode { Toodenimetus = "Kurk 1 tk", Kogus = 22, Hind = 0.89f, Pilt = "kurk_1tk.png", KategooriaId = 2 },
        new Toode { Toodenimetus = "Kartul 1 kg", Kogus = 35, Hind = 1.09f, Pilt = "kartul_1kg.png", KategooriaId = 2 },

        // Maiustused
        new Toode { Toodenimetus = "Piimašokolaad 100 g", Kogus = 20, Hind = 1.49f, Pilt = "sokolaad_100g.png", KategooriaId = 3 },
        new Toode { Toodenimetus = "Küpsised 200 g", Kogus = 14, Hind = 2.29f, Pilt = "kupsised_200g.png", KategooriaId = 3 },
        new Toode { Toodenimetus = "Kummikommid 150 g", Kogus = 17, Hind = 1.79f, Pilt = "kommid_150g.png", KategooriaId = 3 },
        new Toode { Toodenimetus = "Kartulikrõpsud 150 g", Kogus = 19, Hind = 2.19f, Pilt = "kropsud_150g.png", KategooriaId = 3 },
        new Toode { Toodenimetus = "Jäätis 500 ml", Kogus = 10, Hind = 3.49f, Pilt = "jaatis_500ml.png", KategooriaId = 3 }
    };

    public static void LisaKuiPuuduvad(ToodedContext db)
    {
        var olemasolevadNimed = db.Toodetabel
            .Select(t => t.Toodenimetus)
            .ToList();

        var kategooriaIdd = db.Kategooriatabel
            .Select(k => k.Id)
            .ToHashSet();

        var naidised = Naidistooted();
        string allikaKaust = Path.Combine(AppContext.BaseDirectory, "ProductImages");

        foreach (var toode in naidised)
        {
            // Kopeerime pildi kasutaja AppData kausta, kui seda seal veel pole.
            string allikas = Path.Combine(allikaKaust, toode.Pilt);
            string siht = Path.Combine(Kaustad.Pildid, toode.Pilt);

            if (File.Exists(allikas) && !File.Exists(siht))
                File.Copy(allikas, siht);

            // Sama näidistoodet lisatakse andmebaasi ainult ühe korra.
            bool onOlemas = olemasolevadNimed.Any(n =>
                string.Equals(n, toode.Toodenimetus, StringComparison.OrdinalIgnoreCase));

            if (!onOlemas && kategooriaIdd.Contains(toode.KategooriaId))
            {
                db.Toodetabel.Add(toode);
                olemasolevadNimed.Add(toode.Toodenimetus);
            }
        }

        db.SaveChanges();
    }

    /// <summary>
    /// Ülesandes kasutatav tavakasutaja demokonto luuakse siis,
    /// kui administraator on juba olemas.
    /// </summary>
    public static void LooTestKasutajaKuiVaja(ToodedContext db)
    {
        if (!db.Kasutajad.Any(k => k.Roll == "admin"))
            return;

        const string email = "kasutaja@pood.ee";
        if (db.Kasutajad.Any(k => k.Email == email))
            return;

        db.Kasutajad.Add(new Kasutaja
        {
            Nimi = "Kasutaja",
            Email = email,
            ParoolHash = PasswordHelper.Hash("kasutaja123"),
            Roll = "kasutaja"
        });

        db.SaveChanges();
    }
}
