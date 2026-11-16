using SQLite;

namespace DWLQVR_FelevesFeladat
{
    public class PhotoEntry
    {
        [PrimaryKey, AutoIncrement]
        public int Id { get; set; }
        public string? FilePath { get; set; }

        public string? UserFileName { get; set; }

        public double HeadingDegrees { get; set; }

        public string? CompassDirection { get; set; }

        public string? Description { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}