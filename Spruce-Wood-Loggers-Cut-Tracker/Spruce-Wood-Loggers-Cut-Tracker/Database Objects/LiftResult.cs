/**
 * LiftResult
 * Holds the lift result data for the database
 */

namespace Spruce_Wood_Loggers_Cut_Tracker.Database_Objects
{
    internal class LiftResult
    {
        public double thickness { get; set; }
        public double width { get; set; }
        public double length { get; set; }
        public double numberOfLifts { get; set; }
    }
}
