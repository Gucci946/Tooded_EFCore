using System.Drawing;
using System.Windows.Forms;
namespace Tooded_EFCore;

// Rakenduse peamenüü. Siit avatakse teised aknad.
public partial class FormMain : Form
{
    private readonly Button btnTooted = new();
    private readonly Button btnPood = new();
    private readonly Button btnArve = new();
    private readonly Label lblTere = new();

    public FormMain()
    {
        Text = "Toodete pood – peamenüü";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(330, 280);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        lblTere.SetBounds(25, 18, 280, 28);
        lblTere.TextAlign = ContentAlignment.MiddleCenter;
        lblTere.Text = $"Tere, {AktiivneKasutaja.Nimi}! Roll: {AktiivneKasutaja.Roll}";

        SeaNupp(btnTooted, "Tootehaldus", 60, (s, e) => Ava(new Form2()));
        SeaNupp(btnPood, "Pood", 112, (s, e) => Ava(new Form3()));
        SeaNupp(btnArve, "Ostukorv ja arve", 164, (s, e) => Ava(new ArveForm()));

        btnTooted.Enabled = AktiivneKasutaja.OnAdmin;

        Controls.AddRange(new Control[] { lblTere, btnTooted, btnPood, btnArve });
    }

    private void SeaNupp(Button nupp, string tekst, int y, EventHandler kasitleja)
    {
        nupp.Text = tekst;
        nupp.SetBounds(35, y, 260, 38);
        nupp.Click += kasitleja;
    }

    private static void Ava(Form vorm)
    {
        using (vorm)
            vorm.ShowDialog();
    }
}
