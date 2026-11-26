using System.Drawing;
using System.Net.Mail;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

public sealed class LoginForm : Form
{
    private readonly Label lblPealkiri = new();
    private readonly Label lblSelgitus = new();
    private readonly Label lblNimi = new();
    private readonly Label lblEmail = new();
    private readonly Label lblParool = new();
    private readonly Label lblParoolUuesti = new();

    private readonly TextBox txtNimi = new();
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtParool = new();
    private readonly TextBox txtParoolUuesti = new();

    private readonly Button btnTegevus = new();
    private readonly Button btnValju = new();

    private readonly bool looEsimeneAdmin;

    public LoginForm()
    {
        using (var db = new ToodedContext())
        {
            looEsimeneAdmin = !db.Kasutajad.Any();
        }

        LooLiides();
    }

    private void LooLiides()
    {
        Text = looEsimeneAdmin ? "Esimese administraatori loomine" : "Sisselogimine";
        StartPosition = FormStartPosition.CenterScreen;
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;
        MinimizeBox = false;
        ClientSize = new Size(430, looEsimeneAdmin ? 500 : 370);
        BackColor = Color.FromArgb(245, 247, 250);
        Font = new Font("Segoe UI", 10);

        lblPealkiri.SetBounds(30, 22, 370, 36);
        lblPealkiri.Font = new Font("Segoe UI", 19, FontStyle.Bold);
        lblPealkiri.TextAlign = ContentAlignment.MiddleCenter;
        lblPealkiri.Text = looEsimeneAdmin ? "Loo administraator" : "Logi sisse";

        lblSelgitus.SetBounds(30, 65, 370, 42);
        lblSelgitus.TextAlign = ContentAlignment.MiddleCenter;
        lblSelgitus.Text = looEsimeneAdmin
            ? "Andmebaasis pole veel kasutajaid. Loo esimene administraator."
            : "Sisesta oma e-posti aadress ja parool.";

        SeaSilt(lblNimi, "Nimi", 115);
        SeaSisend(txtNimi, 138);

        SeaSilt(lblEmail, "E-posti aadress", looEsimeneAdmin ? 190 : 115);
        SeaSisend(txtEmail, looEsimeneAdmin ? 213 : 138);
        txtEmail.PlaceholderText = "nimi@e-post.ee";

        SeaSilt(lblParool, "Parool", looEsimeneAdmin ? 265 : 190);
        SeaSisend(txtParool, looEsimeneAdmin ? 288 : 213);
        txtParool.UseSystemPasswordChar = true;

        SeaSilt(lblParoolUuesti, "Parool uuesti", 340);
        SeaSisend(txtParoolUuesti, 363);
        txtParoolUuesti.UseSystemPasswordChar = true;

        btnTegevus.Text = looEsimeneAdmin ? "Loo administraator" : "Logi sisse";
        btnTegevus.SetBounds(30, looEsimeneAdmin ? 420 : 280, 370, 40);
        btnTegevus.BackColor = Color.FromArgb(48, 91, 150);
        btnTegevus.ForeColor = Color.White;
        btnTegevus.FlatStyle = FlatStyle.Flat;
        btnTegevus.Click += btnTegevus_Click;

        btnValju.Text = "Välju";
        btnValju.SetBounds(30, looEsimeneAdmin ? 465 : 325, 370, 30);
        btnValju.Click += (s, e) =>
        {
            DialogResult = DialogResult.Cancel;
            Close();
        };

        lblNimi.Visible = txtNimi.Visible = looEsimeneAdmin;
        lblParoolUuesti.Visible = txtParoolUuesti.Visible = looEsimeneAdmin;

        Controls.AddRange(new Control[]
        {
            lblPealkiri, lblSelgitus,
            lblNimi, txtNimi,
            lblEmail, txtEmail,
            lblParool, txtParool,
            lblParoolUuesti, txtParoolUuesti,
            btnTegevus, btnValju
        });

        AcceptButton = btnTegevus;
        CancelButton = btnValju;
    }

    private static void SeaSilt(Label silt, string tekst, int y)
    {
        silt.Text = tekst;
        silt.SetBounds(30, y, 370, 22);
    }

    private static void SeaSisend(TextBox sisend, int y)
    {
        sisend.SetBounds(30, y, 370, 32);
    }

    private void btnTegevus_Click(object? sender, EventArgs e)
    {
        if (looEsimeneAdmin)
            LooAdministraator();
        else
            LogiSisse();
    }

    private void LooAdministraator()
    {
        string nimi = txtNimi.Text.Trim();
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string parool = txtParool.Text;

        if (string.IsNullOrWhiteSpace(nimi))
        {
            MessageBox.Show("Sisesta nimi.", "Kontrolli andmeid");
            txtNimi.Focus();
            return;
        }

        if (!MailAddress.TryCreate(email, out _))
        {
            MessageBox.Show("Sisesta korrektne e-posti aadress.", "Kontrolli andmeid");
            txtEmail.Focus();
            return;
        }

        if (parool.Length < 8)
        {
            MessageBox.Show("Parool peab olema vähemalt 8 märki pikk.", "Kontrolli andmeid");
            txtParool.Focus();
            return;
        }

        if (parool != txtParoolUuesti.Text)
        {
            MessageBox.Show("Paroolid ei ole samad.", "Kontrolli andmeid");
            txtParoolUuesti.Clear();
            txtParoolUuesti.Focus();
            return;
        }

        try
        {
            using var db = new ToodedContext();

            // Kontrollime uuesti, et esimest administraatorit ei loodaks kaks korda.
            if (db.Kasutajad.Any())
            {
                MessageBox.Show("Kasutaja on juba loodud. Logi sisse.");
                Close();
                return;
            }

            var kasutaja = new Kasutaja
            {
                Nimi = nimi,
                Email = email,
                ParoolHash = PasswordHelper.Hash(parool),
                Roll = "admin"
            };

            db.Kasutajad.Add(kasutaja);
            db.SaveChanges();

            // Loome ka ülesande testimiseks tavakasutaja konto.
            TooteAlgandmed.LooTestKasutajaKuiVaja(db);

            AktiivneKasutaja.Sea(kasutaja);
            MessageBox.Show("Administraator on loodud. Tere tulemast!", "Valmis");
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (DbUpdateException)
        {
            MessageBox.Show("Selle e-posti aadressiga kasutaja on juba olemas.", "Viga");
        }
        catch (Exception ex)
        {
            MessageBox.Show("Kasutaja loomine ebaõnnestus:\n" + ex.Message, "Viga");
        }
    }

    private void LogiSisse()
    {
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string parool = txtParool.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrEmpty(parool))
        {
            MessageBox.Show("Sisesta e-post ja parool.", "Kontrolli andmeid");
            return;
        }

        try
        {
            using var db = new ToodedContext();
            var kasutaja = db.Kasutajad
                .SingleOrDefault(k => k.Email == email);

            bool paroolOige = false;
            if (kasutaja != null)
            {
                try
                {
                    paroolOige = PasswordHelper.Verify(parool, kasutaja.ParoolHash);
                }
                catch
                {
                    paroolOige = false;
                }
            }

            if (kasutaja == null || !paroolOige)
            {
                MessageBox.Show("Vale e-posti aadress või parool.", "Sisselogimine ebaõnnestus");
                txtParool.Clear();
                txtParool.Focus();
                return;
            }

            AktiivneKasutaja.Sea(kasutaja);
            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            MessageBox.Show("Sisselogimine ebaõnnestus:\n" + ex.Message, "Viga");
        }
    }
}
