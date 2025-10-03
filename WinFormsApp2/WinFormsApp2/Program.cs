using System;
using System.Windows.Forms;
using Microsoft.EntityFrameworkCore;
using WinFormsApp2.Data;

namespace WinFormsApp2
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            using (var db = new AppDbContext())
            {
                // Cria o arquivo app.db e TODAS as tabelas se ainda não existirem
                db.Database.EnsureCreated();

                // 👉 Se você preferir usar migrações depois, troque por:
                // db.Database.Migrate();
            }

            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new LoginForm());
        }
    }
}
