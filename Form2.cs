
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using System.Globalization;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public partial class Form2 : Form
{
    private readonly ToodedContext _db = new();
    private string? valitudPilt;

    private readonly DataGridView dataGridViewTooted = new();
    private readonly TextBox txtNimetus = new();
    private readonly TextBox txtKogus = new();
    private readonly TextBox txtHind = new();
    private readonly ComboBox comboKategooria = new();
    private readonly PictureBox picturePilt = new();
    private readonly Button btnValiPilt = new();
    private readonly Button btnLisa = new();
    private readonly Button btnUuenda = new();
    private readonly Button btnKustuta = new();
    private readonly Button btnTyhjenda = new();

    public Form2()
    {
        InitializeComponent();

        if (!AktiivneKasutaja.OnAdmin)
        {
            MessageBox.Show("Tootehaldus on lubatud ainult administraatorile.");
            Load += (s, e) => Close();
            return;
        }

        LooLiides();
        LaeKategooriad();
        LaeTooted();
    }

    private void LooLiides()
    {
        Text = "Toodete haldus";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(900, 570);
        MinimumSize = new Size(850, 520);

        dataGridViewTooted.SetBounds(12, 12, 600, 540);
        dataGridViewTooted.Anchor =
            AnchorStyles.Top | AnchorStyles.Bottom |
            AnchorStyles.Left | AnchorStyles.Right;

        dataGridViewTooted.SelectionMode =
            DataGridViewSelectionMode.FullRowSelect;
        dataGridViewTooted.MultiSelect = false;
        dataGridViewTooted.ReadOnly = true;
        dataGridViewTooted.AllowUserToAddRows = false;
        dataGridViewTooted.AutoSizeColumnsMode =
            DataGridViewAutoSizeColumnsMode.Fill;
        dataGridViewTooted.RowHeadersVisible = false;
        dataGridViewTooted.CellClick += dataGridViewTooted_CellClick;

        txtNimetus.SetBounds(635, 20, 245, 28);
        txtNimetus.PlaceholderText = "Toote nimetus";
        txtNimetus.MaxLength = 200;

        txtKogus.SetBounds(635, 58, 245, 28);
        txtKogus.PlaceholderText = "Kogus laos";

        txtHind.SetBounds(635, 96, 245, 28);
        txtHind.PlaceholderText = "Hind €, nt 2,50";

        comboKategooria.SetBounds(635, 134, 245, 28);
        comboKategooria.DropDownStyle = ComboBoxStyle.DropDownList;

        picturePilt.SetBounds(680, 180, 150, 135);
        picturePilt.SizeMode = PictureBoxSizeMode.Zoom;
        picturePilt.BorderStyle = BorderStyle.FixedSingle;

        SeaNupp(btnValiPilt, "Vali pilt", 330, btnValiPilt_Click);
        SeaNupp(btnLisa, "Lisa toode", 372, btnLisa_Click);
        SeaNupp(btnUuenda, "Salvesta muudatused", 414, btnUuenda_Click);
        SeaNupp(btnKustuta, "Kustuta toode", 456, btnKustuta_Click);
        SeaNupp(btnTyhjenda, "Tühjenda väljad", 498,
            (s, e) => TyhjendaVorm());

        Controls.AddRange(new Control[]
        {
            dataGridViewTooted,
            txtNimetus,
            txtKogus,
            txtHind,
            comboKategooria,
            picturePilt,
            btnValiPilt,
            btnLisa,
            btnUuenda,
            btnKustuta,
            btnTyhjenda
        });
    }

    private void SeaNupp(
        Button nupp, string tekst, int y, EventHandler kasitleja)
    {
        nupp.Text = tekst;
        nupp.SetBounds(635, y, 245, 34);
        nupp.Click += kasitleja;
    }

    private void LaeKategooriad()
    {
        comboKategooria.DataSource = _db.Kategooriatabel
            .AsNoTracking()
            .OrderBy(k => k.KategooriaNimetus)
            .ToList();

        comboKategooria.DisplayMember =
            nameof(Kategooria.KategooriaNimetus);

        comboKategooria.ValueMember = nameof(Kategooria.Id);
    }

    private void LaeTooted()
    {
        dataGridViewTooted.DataSource = _db.Toodetabel
            .AsNoTracking()
            .Select(t => new
            {
                t.Id,
                t.Toodenimetus,
                t.Kogus,
                t.Hind,
                t.KategooriaId,
                Kategooria = t.Kategooria.KategooriaNimetus,
                t.Pilt
            })
            .OrderBy(t => t.Id)
            .ToList();

        if (dataGridViewTooted.Columns[nameof(Toode.KategooriaId)] != null)
            dataGridViewTooted.Columns[nameof(Toode.KategooriaId)]!.Visible = false;

        if (dataGridViewTooted.Columns[nameof(Toode.Pilt)] != null)
            dataGridViewTooted.Columns[nameof(Toode.Pilt)]!.Visible = false;
    }

    private void btnValiPilt_Click(object? sender, EventArgs e)
    {
        using var ofd = new OpenFileDialog
        {
            Title = "Vali toote pilt",
            Filter = "Pildifailid (*.jpg;*.jpeg;*.png;*.bmp)|*.jpg;*.jpeg;*.png;*.bmp",
            CheckFileExists = true
        };

        if (ofd.ShowDialog() != DialogResult.OK)
            return;

        try
        {
            using var ajutine = Image.FromFile(ofd.FileName);
            AsendaPilt(new Bitmap(ajutine));
            valitudPilt = ofd.FileName;
        }
        catch (Exception ex)
        {
            MessageBox.Show("Pilti ei saanud avada: " + ex.Message);
        }
    }

    private bool LoeVorm(Toode toode)
    {
        if (string.IsNullOrWhiteSpace(txtNimetus.Text))
        {
            MessageBox.Show("Sisesta toote nimetus.");
            txtNimetus.Focus();
            return false;
        }

        if (!int.TryParse(txtKogus.Text.Trim(), out int kogus) || kogus < 0)
        {
            MessageBox.Show("Kogus peab olema täisarv (0 või rohkem).");
            txtKogus.Focus();
            return false;
        }

        string hinnaTekst = txtHind.Text.Trim().Replace(',', '.');

        if (!decimal.TryParse(
                hinnaTekst,
                NumberStyles.Number,
                CultureInfo.InvariantCulture,
                out decimal hind) || hind < 0)
        {
            MessageBox.Show("Hind peab olema positiivne arv, näiteks 2,50.");
            txtHind.Focus();
            return false;
        }

        if (comboKategooria.SelectedValue is not int kategooriaId)
        {
            MessageBox.Show("Vali kategooria.");
            return false;
        }

        string uusNimetus = txtNimetus.Text.Trim();

        // Kontrollime, kas sama nimega toode on juba olemas.
        // Praegust toodet ei loeta duplikaadiks selle muutmisel.
        bool korduvToode = _db.Toodetabel
            .AsNoTracking()
            .Any(t =>
                t.Id != toode.Id &&
                t.Toodenimetus.Trim().ToUpper() == uusNimetus.ToUpper());

        if (korduvToode)
        {
            MessageBox.Show(
                "Sellise nimega toode on juba olemas. Palun vali teine nimetus.",
                "Toode on juba olemas",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);

            txtNimetus.Focus();
            return false;
        }

        toode.Toodenimetus = uusNimetus;
        toode.Kogus = kogus;

        // Sinu Toode klassis on Hind tüüpi float.
        toode.Hind = (float)Math.Round(hind, 2);

        toode.KategooriaId = kategooriaId;

        if (valitudPilt != null)
        {
            Kaustad.Loo();

            string laiend = Path.GetExtension(valitudPilt);
            string uusFailinimi = $"{Guid.NewGuid():N}{laiend}";
            string siht = Path.Combine(Kaustad.Pildid, uusFailinimi);

            File.Copy(valitudPilt, siht, true);
            toode.Pilt = uusFailinimi;
        }

        return true;
    }

    private int? ValitudId()
    {
        if (dataGridViewTooted.SelectedRows.Count == 0)
        {
            MessageBox.Show("Vali kõigepealt tabelist toode.");
            return null;
        }

        object? väärtus = dataGridViewTooted.SelectedRows[0]
            .Cells[nameof(Toode.Id)].Value;

        return väärtus == null ? null : Convert.ToInt32(väärtus);
    }

    private void TyhjendaVorm()
    {
        txtNimetus.Clear();
        txtKogus.Clear();
        txtHind.Clear();

        if (comboKategooria.Items.Count > 0)
            comboKategooria.SelectedIndex = 0;

        valitudPilt = null;
        AsendaPilt(null);
        dataGridViewTooted.ClearSelection();
        txtNimetus.Focus();
    }

    private void AsendaPilt(Image? uusPilt)
    {
        Image? vana = picturePilt.Image;
        picturePilt.Image = uusPilt;
        vana?.Dispose();
    }

    private void btnLisa_Click(object? sender, EventArgs e)
    {
        var uus = new Toode();

        try
        {
            if (!LoeVorm(uus))
                return;

            _db.Toodetabel.Add(uus);
            _db.SaveChanges();

            LaeTooted();
            TyhjendaVorm();

            MessageBox.Show(
                "Toode lisati.",
                "Valmis",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();

            MessageBox.Show(
                "Sellise nimega toode on juba olemas või andmeid ei saanud salvestada.",
                "Salvestamise viga",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show("Toote lisamine ebaõnnestus: " + ex.Message);
        }
    }

    private void dataGridViewTooted_CellClick(
        object? sender, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0)
            return;

        var rida = dataGridViewTooted.Rows[e.RowIndex];

        txtNimetus.Text =
            rida.Cells[nameof(Toode.Toodenimetus)].Value?.ToString() ?? "";

        txtKogus.Text =
            rida.Cells[nameof(Toode.Kogus)].Value?.ToString() ?? "";

        txtHind.Text = Convert.ToSingle(
            rida.Cells[nameof(Toode.Hind)].Value)
            .ToString("0.00", CultureInfo.CurrentCulture);

        comboKategooria.SelectedValue =
            rida.Cells[nameof(Toode.KategooriaId)].Value;

        valitudPilt = null;

        AsendaPilt(
            Kaustad.LaePilt(
                rida.Cells[nameof(Toode.Pilt)].Value?.ToString()));
    }

    private void btnUuenda_Click(object? sender, EventArgs e)
    {
        if (ValitudId() is not int id)
            return;

        var toode = _db.Toodetabel.Find(id);

        if (toode == null)
        {
            MessageBox.Show("Valitud toodet enam ei leitud.");
            LaeTooted();
            return;
        }

        try
        {
            if (!LoeVorm(toode))
                return;

            _db.SaveChanges();
            LaeTooted();

            MessageBox.Show("Toote andmed salvestati.");
        }
        catch (DbUpdateException)
        {
            _db.ChangeTracker.Clear();

            MessageBox.Show(
                "Sellise nimega toode on juba olemas või andmeid ei saanud salvestada.",
                "Salvestamise viga",
                MessageBoxButtons.OK,
                MessageBoxIcon.Warning);
        }
        catch (Exception ex)
        {
            MessageBox.Show(
                "Muudatuste salvestamine ebaõnnestus: " + ex.Message);
        }
    }

    private void btnKustuta_Click(object? sender, EventArgs e)
    {
        if (ValitudId() is not int id)
            return;

        if (MessageBox.Show(
                "Kas soovid valitud toote kustutada?",
                "Kinnitus",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        var toode = _db.Toodetabel.Find(id);

        if (toode == null)
            return;

        try
        {
            _db.Toodetabel.Remove(toode);
            _db.SaveChanges();

            Ostukorv.EemaldaToode(id);

            TyhjendaVorm();
            LaeTooted();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Toote kustutamine ebaõnnestus: " + ex.Message);
        }
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        AsendaPilt(null);
        _db.Dispose();

        base.OnFormClosed(e);
    }
}
