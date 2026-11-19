using System.Drawing;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;

namespace Tooded_EFCore;

// Esimene aken: kontrollib kasutajanime/e-posti ja parooli.
public partial class LoginForm : Form
{
    private readonly TextBox txtEmail = new();
    private readonly TextBox txtParool = new();
    private readonly Button btnLogin = new();
    private readonly Label lblVeateade = new();

    public LoginForm()
    {
        Text = "Sisselogimine – Toodete pood";
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(340, 235);
        FormBorderStyle = FormBorderStyle.FixedDialog;
        MaximizeBox = false;

        var lblPealkiri = new Label
        {
            Text = "TOODETE POOD",
            Font = new Font("Arial", 15, FontStyle.Bold),
            TextAlign = ContentAlignment.MiddleCenter,
            Bounds = new Rectangle(25, 15, 290, 30)
        };

        txtEmail.SetBounds(45, 62, 250, 28);
        txtEmail.PlaceholderText = "E-posti aadress";

        txtParool.SetBounds(45, 100, 250, 28);
        txtParool.PlaceholderText = "Parool";
        txtParool.UseSystemPasswordChar = true;

        btnLogin.SetBounds(45, 140, 250, 35);
        btnLogin.Text = "Logi sisse";
        btnLogin.Click += btnLogin_Click;

        lblVeateade.SetBounds(25, 181, 290, 35);
        lblVeateade.ForeColor = Color.Red;
        lblVeateade.TextAlign = ContentAlignment.MiddleCenter;

        AcceptButton = btnLogin;
        Controls.AddRange(new Control[] { lblPealkiri, txtEmail, txtParool, btnLogin, lblVeateade });
    }

    private void btnLogin_Click(object? sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim().ToLowerInvariant();
        string parool = txtParool.Text;

        if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(parool))
        {
            lblVeateade.Text = "Sisesta e-post ja parool.";
            return;
        }

        try
        {
            using var db = new ToodedContext();
            var kasutaja = db.Kasutajad.FirstOrDefault(k => k.Email == email);

            // Sama veateade mõlemal juhul: e-posti olemasolu ei avaldata.
            if (kasutaja == null || !PasswordHelper.Verify(parool, kasutaja.ParoolHash))
            {
                lblVeateade.Text = "Vale e-post või parool.";
                txtParool.Clear();
                return;
            }

            AktiivneKasutaja.Nimi = kasutaja.Nimi;
            AktiivneKasutaja.Email = kasutaja.Email;
            AktiivneKasutaja.Roll = kasutaja.Roll;

            var menyy = new FormMain();
            menyy.FormClosed += (s, args) => Close();
            menyy.Show();
            Hide();
        }
        catch (Exception ex)
        {
            lblVeateade.Text = "Andmebaasiga ühenduse viga.";
            MessageBox.Show(ex.Message, "Sisselogimise viga");
        }
    }
}
