using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Security;

namespace WinFormsApp2
{
    public partial class LoginForm : Form
    {
        public LoginForm()
        {
            InitializeComponent();
            this.AcceptButton = btnLogin;
            this.btnLogin.Click += btnLogin_Click;
            this.btnRegister.Click += btnRegister_Click;
        }

        private void btnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = "";
            var email = txtEmail.Text.Trim().ToLower();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
            { lblError.Text = "Informe e-mail e senha."; return; }

            using var db = new AppDbContext();
            var user = db.Users.FirstOrDefault(u => u.Email == email);

            if (user == null || !PasswordHasher.VerifyPassword(password, user.PasswordHash))
            { lblError.Text = "E-mail ou senha inválidos."; return; }

            user.LastLoginAt = DateTime.UtcNow;
            db.SaveChanges();

            AppSession.SignIn(user);

            var main = new MainForm();
            main.FormClosed += (s, args) => this.Close();
            main.Show();
            this.Hide();
        }

        private void btnRegister_Click(object? sender, EventArgs e)
        {
            using var reg = new RegisterForm();
            reg.ShowDialog();
        }
    }
}
