using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Net;
using System.Net.Mail;
using PdfSharpCore.Drawing;
using PdfSharpCore.Pdf;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

// Ostukorvi kuvamine, PDF-arve loomine ja arve e-postiga saatmine.
public partial class ArveForm : Form
{
    private readonly ListBox listOstukorv = new();
    private readonly Label lblKokku = new();
    private readonly TextBox txtEmail = new();
    private readonly Button btnEemalda = new();
    private readonly Button btnGenPDF = new();
    private readonly Button btnSaadaEmail = new();
    private string? viimanePdf;

    public ArveForm()
    {
        Text = "Ostukorv ja arve";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(650, 410);
        MinimumSize = new Size(650, 410);

        listOstukorv.SetBounds(20, 20, 390, 320);
        listOstukorv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left;

        lblKokku.SetBounds(20, 350, 390, 30);
        lblKokku.Font = new Font(Font, FontStyle.Bold);
        lblKokku.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;

        txtEmail.SetBounds(430, 20, 200, 28);
        txtEmail.PlaceholderText = "Saaja e-posti aadress";

        SeaNupp(btnEemalda, "Eemalda valitud rida", 70, btnEemalda_Click);
        SeaNupp(btnGenPDF, "Loo PDF-arve", 115, btnGenPDF_Click);
        SeaNupp(btnSaadaEmail, "Saada arve e-postiga", 160, btnSaadaEmail_Click);

        Controls.AddRange(new Control[]
        {
            listOstukorv, lblKokku, txtEmail,
            btnEemalda, btnGenPDF, btnSaadaEmail
        });

        VärskendaKorviAndmed();
        NaitaKorvi();
    }

    // Laeme ostukorvi toodete värske hinna ja nime, sest admin võis neid vahepeal muuta.
    private void VärskendaKorviAndmed()
    {
        using var db = new ToodedContext();
        foreach (var rida in Ostukorv.Ridad.ToList())
        {
            var värskeToode = db.Toodetabel.AsNoTracking()
                .FirstOrDefault(t => t.Id == rida.Toode.Id);

            if (värskeToode == null)
                Ostukorv.Ridad.Remove(rida);
            else
                rida.Toode = värskeToode;
        }
    }

    private void SeaNupp(Button nupp, string tekst, int y, EventHandler kasitleja)
    {
        nupp.Text = tekst;
        nupp.SetBounds(430, y, 200, 36);
        nupp.Click += kasitleja;
    }

    private void NaitaKorvi()
    {
        listOstukorv.Items.Clear();
        foreach (var rida in Ostukorv.Ridad)
            listOstukorv.Items.Add(rida);

        lblKokku.Text = $"Kokku: {Ostukorv.Kokku:F2} €";
        btnGenPDF.Enabled = Ostukorv.Ridad.Count > 0;
        btnSaadaEmail.Enabled = viimanePdf != null && File.Exists(viimanePdf);
    }

    private void btnEemalda_Click(object? sender, EventArgs e)
    {
        if (listOstukorv.SelectedItem is not OstukorviRida rida)
        {
            MessageBox.Show("Vali ostukorvist rida.");
            return;
        }

        Ostukorv.Ridad.Remove(rida);
        viimanePdf = null; // vana PDF ei kajasta enam uut ostukorvi
        NaitaKorvi();
    }

    private void btnGenPDF_Click(object? sender, EventArgs e)
    {
        if (Ostukorv.Ridad.Count == 0)
        {
            MessageBox.Show("Ostukorv on tühi.");
            return;
        }

        try
        {
            Kaustad.Loo();
            viimanePdf = Path.Combine(Kaustad.Arved, $"Arve_{DateTime.Now:yyyyMMdd_HHmmss}.pdf");

            using var dokument = new PdfDocument();
            PdfPage leht = dokument.AddPage();
            XGraphics gfx = XGraphics.FromPdfPage(leht);

            var unicode = new XPdfFontOptions(PdfFontEncoding.Unicode);
            var pealkiri = new XFont("Arial", 20, XFontStyle.Bold, unicode);
            var tavaline = new XFont("Arial", 11, XFontStyle.Regular, unicode);
            var paks = new XFont("Arial", 14, XFontStyle.Bold, unicode);

            gfx.DrawString("ARVE", pealkiri, XBrushes.Black,
                new XRect(0, 30, leht.Width, 30), XStringFormats.TopCenter);
            gfx.DrawString($"Kuupäev: {DateTime.Now:dd.MM.yyyy HH:mm}", tavaline, XBrushes.Black, 40, 90);
            gfx.DrawString($"Klient: {AktiivneKasutaja.Nimi}", tavaline, XBrushes.Black, 40, 110);

            double y = 150;
            foreach (var rida in Ostukorv.Ridad)
            {
                if (y > leht.Height - 70)
                {
                    gfx.Dispose();
                    leht = dokument.AddPage();
                    gfx = XGraphics.FromPdfPage(leht);
                    y = 50;
                    gfx.DrawString("ARVE – jätkub", paks, XBrushes.Black, 40, y);
                    y += 35;
                }

                gfx.DrawString(rida.ToString(), tavaline, XBrushes.Black, 40, y);
                y += 22;
            }

            if (y > leht.Height - 55)
            {
                gfx.Dispose();
                leht = dokument.AddPage();
                gfx = XGraphics.FromPdfPage(leht);
                y = 60;
            }

            gfx.DrawString($"KOKKU: {Ostukorv.Kokku:F2} €", paks, XBrushes.Black, 40, y + 18);
            gfx.Dispose();
            dokument.Save(viimanePdf);

            NaitaKorvi();
            MessageBox.Show($"PDF-arve loodi edukalt:\n{viimanePdf}", "Arve valmis",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            viimanePdf = null;
            NaitaKorvi();
            MessageBox.Show("PDF-arve loomine ebaõnnestus:\n" + ex.Message);
        }
    }

    private async void btnSaadaEmail_Click(object? sender, EventArgs e)
    {
        if (viimanePdf == null || !File.Exists(viimanePdf))
        {
            MessageBox.Show("Loo enne PDF-arve.");
            return;
        }

        string saaja = txtEmail.Text.Trim();
        if (!MailAddress.TryCreate(saaja, out _))
        {
            MessageBox.Show("Sisesta korrektne e-posti aadress.");
            return;
        }

        // Parooli ei salvestata koodifaili. See loetakse Windowsi muutujatest.
        string saatja = Environment.GetEnvironmentVariable("TOODED_SMTP_EMAIL") ?? "";
        string rakenduseParool = Environment.GetEnvironmentVariable("TOODED_SMTP_APP_PASSWORD") ?? "";

        if (string.IsNullOrWhiteSpace(saatja) || string.IsNullOrWhiteSpace(rakenduseParool))
        {
            MessageBox.Show(
                "E-posti saatmine pole veel seadistatud.\n\n" +
                "Lisa Windowsi kasutajamuutujad:\n" +
                "TOODED_SMTP_EMAIL = sinu Gmaili aadress\n" +
                "TOODED_SMTP_APP_PASSWORD = Google'i rakenduse parool\n\n" +
                "Seejärel sulge ja ava Visual Studio uuesti.",
                "E-post pole seadistatud");
            return;
        }

        btnSaadaEmail.Enabled = false;
        try
        {
            // Enne kirja saatmist kontrollime, et laos oleks endiselt vajalik kogus.
            using (var kontrollDb = new ToodedContext())
            {
                foreach (var rida in Ostukorv.Ridad)
                {
                    var andmebaasiToode = kontrollDb.Toodetabel.AsNoTracking()
                        .FirstOrDefault(t => t.Id == rida.Toode.Id);
                    if (andmebaasiToode == null || andmebaasiToode.Kogus < rida.Kogus)
                    {
                        MessageBox.Show($"Toote '{rida.Toode.Toodenimetus}' laoseis on muutunud. Ava pood uuesti ja kontrolli kogust.");
                        return;
                    }
                }
            }

            using var kiri = new MailMessage
            {
                From = new MailAddress(saatja),
                Subject = "Toodete poe arve",
                Body = $"Tere, {AktiivneKasutaja.Nimi}!\n\nSaadan teile ostu arve PDF-failina.\n\nParimate soovidega\nToodete pood",
                IsBodyHtml = false
            };
            kiri.To.Add(saaja);
            kiri.Attachments.Add(new Attachment(viimanePdf));

            using var smtp = new SmtpClient("smtp.gmail.com", 587)
            {
                Credentials = new NetworkCredential(saatja, rakenduseParool.Replace(" ", "")),
                EnableSsl = true,
                DeliveryMethod = SmtpDeliveryMethod.Network
            };

            await smtp.SendMailAsync(kiri);

            // Vähendame laoseisu pärast edukat kirja saatmist.
            using var db = new ToodedContext();
            using var transaction = db.Database.BeginTransaction();

            foreach (var rida in Ostukorv.Ridad)
            {
                var toode = db.Toodetabel.FirstOrDefault(t => t.Id == rida.Toode.Id);
                if (toode == null || toode.Kogus < rida.Kogus)
                    throw new InvalidOperationException($"Toote '{rida.Toode.Toodenimetus}' laoseis muutus saatmise ajal.");

                toode.Kogus -= rida.Kogus;
            }

            db.SaveChanges();
            transaction.Commit();

            Ostukorv.Tyhjenda();
            viimanePdf = null;
            NaitaKorvi();
            MessageBox.Show("Arve saadeti e-postiga ja ost kinnitati.", "Valmis",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show("E-kirja saatmine või ostu kinnitamine ebaõnnestus:\n" + ex.Message);
        }
        finally
        {
            NaitaKorvi();
        }
    }
}
