using Microsoft.EntityFrameworkCore;
using System.Windows;

/**
 * PersistenceSetUp
 * Set up database persistence for the application.
 */

namespace Spruce_Wood_Loggers_Cut_Tracker.Persistence
{
    class PersistenceSetUp
    {

        public static void ConnectToDatabase()
        {
            try
            {
                using (var db = new AppDbContext())
                {
                    db.Database.Migrate();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to the database: {ex.Message}\n\nApplication may need to be restarted.",
                    "Database Connection Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
        }
    }
}
