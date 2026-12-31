using System.IO;

/**
 * AppPaths
 * Handles default program paths for related application data
 * Path is changed based on whether the application is running in debug mode or release mode.
 */

namespace Spruce_Wood_Loggers_Cut_Tracker.Helper_Classes
{
    internal class AppPaths
    {
#if DEBUG
        public static readonly string AppDataDirectory = AppDomain.CurrentDomain.BaseDirectory;
#else
        public static readonly string AppDataDirectory =
        Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.CommonApplicationData),
            "Spruce-Wood-Loggers-Cut-Tracker");
#endif

        public static readonly string ConfigPath = Path.Combine(AppDataDirectory, "CutTrackerDBSettings.json");

        public static readonly string ReportsDirectory = Path.Combine(AppDataDirectory, "Daily-Reports");

        public static void EnsureAppDataDirectoryExists()
        {
            if (!Directory.Exists(AppDataDirectory))
            {
                Directory.CreateDirectory(AppDataDirectory);
            }

            if (!Directory.Exists(ReportsDirectory))
            {
                Directory.CreateDirectory(ReportsDirectory);
            }
        }
    }
}
