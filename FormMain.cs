using System.Drawing;
using System.Windows.Forms;

namespace Tooded_EFCore;

public partial class FormMain : Form
{
    private readonly Label lblTere = new();
    private readonly Button btnTooted = new();
    private readonly Button btnKasutajad = new();
    private readonly Button btnPood = new();
    private readonly Button btnArve = new();
    private readonly Button btnLogiValja = new();

    public bool LogiValja { get; private set; }

    public FormMain()
    {
        Text = "Peamenüü";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        ClientSize = new Size(350, 390);
        Font = new Font("Segoe UI", 10);

        lblTere.SetBounds(20, 18, 310, 55);
        lblTere.TextAlign = ContentAlignment.MiddleCenter;
        lblTere.Font = new Font("Segoe UI", 11, FontStyle.Bold);
        lblTere.Text = $"Tere, {AktiivneKasutaja.Nimi}!\nRoll: {AktiivneKasutaja.Roll}";

        int y = 85;
        if (AktiivneKasutaja.OnAdmin)
        {
            SeaNupp(btnTooted, "Tootehaldus", y,
                (s, e) => Ava(new Form2()));
            y += 50;

            SeaNupp(btnKasutajad, "Kasutajate haldus", y,
                (s, e) => Ava(new KasutajadForm()));
            y += 50;
        }

        SeaNupp(btnPood, "Pood", y,
            (s, e) => Ava(new Form3()));
        y += 50;

        SeaNupp(btnArve, "Ostukorv ja arve", y,
            (s, e) => Ava(new ArveForm()));
        y += 55;

        btnLogiValja.Text = "Logi välja";
        btnLogiValja.SetBounds(45, y, 260, 38);
        btnLogiValja.Click += (s, e) =>
        {
            LogiValja = true;
            Close();
        };

        Controls.Add(lblTere);
        Controls.Add(btnPood);
        Controls.Add(btnArve);
        Controls.Add(btnLogiValja);
        if (AktiivneKasutaja.OnAdmin)
        {
            Controls.Add(btnTooted);
            Controls.Add(btnKasutajad);
        }
    }

    private static void SeaNupp(
        Button nupp,
        string tekst,
        int y,
        EventHandler kasitleja)
    {
        nupp.Text = tekst;
        nupp.SetBounds(45, y, 260, 40);
        nupp.Click += kasitleja;
    }

    private void Ava(Form vorm)
    {
        using (vorm)
        {
            vorm.ShowDialog(this);
        }
    }
}
