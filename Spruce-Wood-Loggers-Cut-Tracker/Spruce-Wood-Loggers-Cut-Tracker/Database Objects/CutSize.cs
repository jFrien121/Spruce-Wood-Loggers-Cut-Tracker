/**
 * CutSize
 * Holds the cut size data (thickness and width) for the database
 */

namespace Spruce_Wood_Loggers_Cut_Tracker.Database_Objects
{
    class CutSize
    {
        public int id { get; set; } // primary key
        public double thickness { get; set; }
        public double width { get; set; }
    }
}
