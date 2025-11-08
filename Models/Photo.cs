namespace MSSquareAPI.Models
{
    public class Photo
    {
        public int PhotoId { get; set; }
        public int AlbumId { get; set; }
        public string? FileName { get; set; }
        public string? FilePath { get; set; }   // URL or relative path
        public bool? IsSelectedByUser { get; set; }
        public DateTime? UploadedDate { get; set; }
    }
}
