
using System;
using System.Windows.Forms;
using LostAndFoundDesktop.Repo;
using LostAndFoundDesktop.Services;
using LostAndFoundDesktop.UI;

namespace LostAndFoundDesktop
{
    internal static class Program
    {
        
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                DatabaseConnection db = new DatabaseConnection();
                db.TestConnection();

                AuthService auth = new AuthService(db);
                ItemService items = new ItemService(new ItemRepository(db));
                Application.Run(new WelcomeForm(auth, items));
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Could not connect to SQL Server.\n\n" +
                    ex.Message +
                    "\n\nFirst run Database " +
                    "and check the connection string in Repo",
                    "Database connection",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
