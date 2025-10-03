using System;
using System.Linq;
using System.Windows.Forms;
using WinFormsApp2.Data;
using WinFormsApp2.Models;
using WinFormsApp2.Security;

namespace WinFormsApp2
{
    public partial class RegisterForm : Form
    {
        public RegisterForm()
        {
            InitializeComponent();

            // Garante que o clique está ligado (mesmo se o Designer não ligou)
            this.AcceptButton = btnCreate;
            this.btnCreate.Click += btnCreate_Click;
        }

        private void btnCreate_Click(object? sender, EventArgs e)
        {
            lblError.Text = "";

            var name = txtName.Text.Trim();
            var email = txtEmail.Text.Trim().ToLower();
            var password = txtPassword.Text;

            if (string.IsNullOrWhiteSpace(name) ||
                string.IsNullOrWhiteSpace(email) ||
                string.IsNullOrWhiteSpace(password))
            { lblError.Text = "Preencha todos os campos."; return; }

            using var db = new AppDbContext();

            if (db.Users.Any(u => u.Email == email))
            { lblError.Text = "E-mail já cadastrado."; return; }

            db.Users.Add(new User
            {
                Name = name,
                Email = email,
                PasswordHash = PasswordHasher.HashPassword(password)
            });
            db.SaveChanges();

            MessageBox.Show("Usuário criado! Agora faça o login.");
            Close();
        }
    }
}
