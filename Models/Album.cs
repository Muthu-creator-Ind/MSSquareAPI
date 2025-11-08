namespace MSSquareAPI.Models
{
    public class Album
    {
        public int AlbumId { get; set; }
        public string? AlbumName { get; set; }
        public string? Description { get; set; }

        // 6-digit unique key for sharing
        public string? AccessKey { get; set; }

        public string? CreatedBy { get; set; }
        public DateTime CreatedDate { get; set; }
        public string? ClientName { get; set; }
        
        // Optional: path or URL to cover image
        public string? CoverImagePath { get; set; }

        // Collection of photos
        public List<Photo>? Photos { get; set; } = new();
    }
}
