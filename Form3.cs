using System.Drawing;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

// Poevaade: iga kategooria on eraldi vahelehel.
public partial class Form3 : Form
{
    private readonly ToodedContext _db = new();
    private readonly TabControl tabPood = new();
    private readonly Label lblOstukorv = new();

    public Form3()
    {
        InitializeComponent();
        Text = "Pood";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(970, 680);
        MinimumSize = new Size(800, 550);

        tabPood.SetBounds(10, 10, 950, 620);
        tabPood.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;

        lblOstukorv.SetBounds(15, 638, 930, 25);
        lblOstukorv.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblOstukorv.Font = new Font(Font, FontStyle.Bold);

        Controls.Add(tabPood);
        Controls.Add(lblOstukorv);
        LaePood();
    }

    private void LaePood()
    {
        tabPood.TabPages.Clear();

        var kategooriad = _db.Kategooriatabel
            .Include(k => k.Tooded)
            .OrderBy(k => k.Kategooria_nimetus)
            .ToList();

        foreach (var kat in kategooriad)
        {
            var leht = new TabPage(kat.Kategooria_nimetus) { AutoScroll = true };
            int i = 0;

            foreach (var toode in kat.Tooded.OrderBy(t => t.Toodenimetus))
            {
                var kaart = LooTootekaart(toode);
                kaart.Location = new Point(12 + (i % 5) * 180, 12 + (i / 5) * 260);
                leht.Controls.Add(kaart);
                i++;
            }

            if (i == 0)
            {
                leht.Controls.Add(new Label
                {
                    AutoSize = true,
                    Location = new Point(20, 20),
                    Text = "Selles kategoorias pole veel tooteid."
                });
            }

            tabPood.TabPages.Add(leht);
        }

        UuendaOstukorviTekst();
    }

    private Panel LooTootekaart(Toode t)
    {
        var kaart = new Panel
        {
            Size = new Size(165, 245),
            BorderStyle = BorderStyle.FixedSingle
        };

        var pilt = new PictureBox
        {
            Bounds = new Rectangle(8, 8, 147, 130),
            SizeMode = PictureBoxSizeMode.Zoom,
            Image = Kaustad.LaePilt(t.Pilt)
        };

        var silt = new Label
        {
            Bounds = new Rectangle(8, 143, 147, 42),
            TextAlign = ContentAlignment.MiddleCenter,
            Text = $"{t.Toodenimetus}\n{t.Hind:F2} €"
        };

        var kogus = new NumericUpDown
        {
            Bounds = new Rectangle(8, 195, 55, 28),
            Minimum = 1,
            Maximum = Math.Max(1, t.Kogus),
            Value = 1,
            Enabled = t.Kogus > 0
        };

        var nupp = new Button
        {
            Bounds = new Rectangle(70, 194, 85, 30),
            Text = "Lisa korvi",
            Enabled = t.Kogus > 0
        };

        nupp.Click += (s, e) =>
        {
            if (Ostukorv.Lisa(t, (int)kogus.Value, out string teade))
            {
                MessageBox.Show(teade, "Ostukorv", MessageBoxButtons.OK, MessageBoxIcon.Information);
                UuendaOstukorviTekst();
            }
            else
            {
                MessageBox.Show(teade, "Ostukorv", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        };

        pilt.Click += (s, e) => MessageBox.Show(
            $"{t.Toodenimetus}\nHind: {t.Hind:F2} €\nLaos: {t.Kogus} tk",
            "Toote info");

        kaart.Controls.AddRange(new Control[] { pilt, silt, kogus, nupp });
        return kaart;
    }

    private void UuendaOstukorviTekst()
    {
        lblOstukorv.Text = $"Ostukorvis tooteid: {Ostukorv.Ridad.Sum(r => r.Kogus)} tk    Kokku: {Ostukorv.Kokku:F2} €";
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        foreach (TabPage leht in tabPood.TabPages)
        {
            foreach (Control kaart in leht.Controls)
            {
                if (kaart is Panel panel)
                {
                    foreach (Control child in panel.Controls)
                        if (child is PictureBox pb) pb.Image?.Dispose();
                }
            }
        }

        _db.Dispose();
        base.OnFormClosed(e);
    }
}
