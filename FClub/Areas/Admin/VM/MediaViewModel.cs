namespace FClub.Areas.Admin.VM
{
    public class MediaViewModel
    {
        public int Id { get; set; }
        public string Url { get; set; } = string.Empty;
        public string? ThumbnailUrl { get; set; }
        public string? TitleAr { get; set; }
        public string? TitleEn { get; set; }
        public string? CaptionAr { get; set; }
        public string? CaptionEn { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
