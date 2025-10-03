using System;
using System.Windows.Forms;

namespace WinFormsApp2
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            this.Load += MainForm_Load;
        }

        private void MainForm_Load(object? sender, EventArgs e)
        {
            if (!AppSession.IsAuthenticated)
            {
                MessageBox.Show("Você não está autenticado.");
                Close();
                return;
            }

            Text = $"Bem-vindo, {AppSession.CurrentUser!.Name}";
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            AppSession.SignOut();
            Close();
        }
    }
}
