/**
 * StandardSizeRelationship
 * Holds the relationship data between standard sizes and cut sizes for the database
 */

namespace Spruce_Wood_Loggers_Cut_Tracker.Database_Objects
{
    class StandardSizeRelationship
    {
        public int id { get; set; } // primary key
        public int StandardNumPiecesId { get; set; } // foreign key to StandardSize
        public StandardNumPieces StandardNumPieces { get; set; } // navigation property to StandardSize
        public int CutSizeId { get; set; } // foreign key to Size
        public CutSize CutSize { get; set; } // navigation property to Size
    }
}
