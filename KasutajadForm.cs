using System.Drawing;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public sealed class KasutajadForm : Form
{
    private readonly ToodedContext _db = new();
    private readonly DataGridView grid = new();
    private readonly TextBox txtNimi = new();
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtParool = new();
    private readonly ComboBox cmbRoll = new();
    private readonly Button btnLisa = new();
    private readonly Button btnKustuta = new();
    private readonly Button btnUuenda = new();

    public KasutajadForm()
    {
        if (!AktiivneKasutaja.OnAdmin)
        {
            Shown += (s, e) =>
            {
                MessageBox.Show("Sellele lehele pääseb ainult administraator.");
                Close();
            };
            return;
        }

        LooLiides();
        LaeKasutajad();
    }

    private void LooLiides()
    {
        Text = "Kasutajate haldus";
        StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(820, 500);
        MinimumSize = new Size(820, 500);

        grid.SetBounds(15, 15, 490, 455);
        grid.ReadOnly = true;
        grid.AllowUserToAddRows = false;
        grid.MultiSelect = false;
        grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        grid.RowHeadersVisible = false;

        SeaSilt("Nimi", 20);
        txtNimi.SetBounds(530, 43, 270, 30);
        txtNimi.PlaceholderText = "Kasutaja nimi";

        SeaSilt("E-posti aadress", 88);
        txtEmail.SetBounds(530, 111, 270, 30);
        txtEmail.PlaceholderText = "nimi@e-post.ee";

        SeaSilt("Parool", 156);
        txtParool.SetBounds(530, 179, 270, 30);
        txtParool.UseSystemPasswordChar = true;

        SeaSilt("Roll", 224);
        cmbRoll.SetBounds(530, 247, 270, 30);
        cmbRoll.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRoll.Items.AddRange(new object[] { "kasutaja", "admin" });
        cmbRoll.SelectedIndex = 0;

        btnLisa.Text = "Lisa kasutaja";
        btnLisa.SetBounds(530, 300, 270, 38);
        btnLisa.Click += btnLisa_Click;

        btnUuenda.Text = "Värskenda nimekirja";
        btnUuenda.SetBounds(530, 346, 270, 38);
        btnUuenda.Click += (s, e) => LaeKasutajad();

        btnKustuta.Text = "Kustuta valitud kasutaja";
        btnKustuta.SetBounds(530, 392, 270, 38);
        btnKustuta.Click += btnKustuta_Click;

        Controls.AddRange(new Control[]
        {
            grid, txtNimi, txtEmail, txtParool, cmbRoll,
            btnLisa, btnUuenda, btnKustuta
        });

        foreach (Control c in Controls)
        {
            if (c is Label label)
                label.Font = new Font("Segoe UI", 9, FontStyle.Bold);
        }
    }

    private void SeaSilt(string tekst, int y)
    {
        Controls.Add(new Label
        {
            Text = tekst,
            Bounds = new Rectangle(530, y, 270, 22),
            Font = new Font("Segoe UI", 9, FontStyle.Bold)
        });
    }

    private void LaeKasutajad()
    {
        grid.DataSource = _db.Kasutajad
            .OrderBy(k => k.Nimi)
            .Select(k => new
            {
                k.Id,
                k.Nimi,
                k.Email,
                k.Roll
            })
            .ToList();

        if (grid.Columns["Id"] != null)
            grid.Columns["Id"]!.Visible = false;
    }

    private void btnLisa_Click(object? sender, EventArgs e)
    {
        string nimi = txtNimi.Text.Trim();
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string parool = txtParool.Text;

        if (string.IsNullOrWhiteSpace(nimi))
        {
            MessageBox.Show("Sisesta kasutaja nimi.");
            return;
        }

        if (!MailAddress.TryCreate(email, out _))
        {
            MessageBox.Show("Sisesta korrektne e-posti aadress.");
            return;
        }

        if (parool.Length < 8)
        {
            MessageBox.Show("Parool peab olema vähemalt 8 märki pikk.");
            return;
        }

        if (_db.Kasutajad.Any(k => k.Email == email))
        {
            MessageBox.Show("Selle e-posti aadressiga kasutaja on juba olemas.");
            return;
        }

        var kasutaja = new Kasutaja
        {
            Nimi = nimi,
            Email = email,
            ParoolHash = PasswordHelper.Hash(parool),
            Roll = cmbRoll.SelectedItem?.ToString() ?? "kasutaja"
        };

        try
        {
            _db.Kasutajad.Add(kasutaja);
            _db.SaveChanges();
            txtNimi.Clear();
            txtEmail.Clear();
            txtParool.Clear();
            cmbRoll.SelectedIndex = 0;
            LaeKasutajad();
            MessageBox.Show("Kasutaja lisati.", "Valmis");
        }
        catch (DbUpdateException)
        {
            MessageBox.Show("Kasutajat ei saanud lisada. Kontrolli e-posti aadressi.");
        }
    }

    private void btnKustuta_Click(object? sender, EventArgs e)
    {
        if (grid.SelectedRows.Count == 0)
        {
            MessageBox.Show("Vali tabelist kasutaja.");
            return;
        }

        int id = Convert.ToInt32(grid.SelectedRows[0].Cells["Id"].Value);
        if (id == AktiivneKasutaja.Id)
        {
            MessageBox.Show("Sa ei saa enda kontot kustutada.");
            return;
        }

        var kasutaja = _db.Kasutajad.Find(id);
        if (kasutaja == null)
            return;

        if (kasutaja.Roll == "admin" &&
            _db.Kasutajad.Count(k => k.Roll == "admin") <= 1)
        {
            MessageBox.Show("Viimast administraatorit ei saa kustutada.");
            return;
        }

        if (MessageBox.Show(
                $"Kas kustutan kasutaja {kasutaja.Nimi}?",
                "Kinnitamine",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question) != DialogResult.Yes)
            return;

        _db.Kasutajad.Remove(kasutaja);
        _db.SaveChanges();
        LaeKasutajad();
    }

    protected override void OnFormClosed(FormClosedEventArgs e)
    {
        _db.Dispose();
        base.OnFormClosed(e);
    }
}
