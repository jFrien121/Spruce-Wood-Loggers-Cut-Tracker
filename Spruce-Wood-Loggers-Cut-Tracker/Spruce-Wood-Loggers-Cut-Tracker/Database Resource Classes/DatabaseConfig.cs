using Spruce_Wood_Loggers_Cut_Tracker.Helper_Classes;
using System.Windows;

/**
 * DatabaseConfig
 * Holds the database configuration data for the application database connection.
 */

namespace Spruce_Wood_Loggers_Cut_Tracker
{
    class DatabaseConfig
    {
        public string ipAddress { get; set; }
        public int port { get; set; }
        public string databaseName { get; set; }
        public string username { get; set; }
        public string password { get; set; }

        public static string getConfigPath()
        {
            try
            {
                AppPaths.EnsureAppDataDirectoryExists();
                return AppPaths.ConfigPath;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error getting program directory: {ex.Message}\n\nApplication may need to be restarted.",
                    "Database Settings Path Error",
                    MessageBoxButton.OK,
                    MessageBoxImage.Error);
            }
            return "";
        }
    }
}
