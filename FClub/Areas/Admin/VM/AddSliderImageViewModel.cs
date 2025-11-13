using System.ComponentModel.DataAnnotations;

namespace FClub.Areas.Admin.VM
{
    public class AddSliderImageViewModel
    {
        [Required(ErrorMessage = "يجب اختيار صورة")]
        public IFormFile? MediaFile { get; set; }

        [Display(Name = "العنوان العربي")]
        public string? TitleAr { get; set; }

        [Display(Name = "العنوان الإنجليزي")]
        public string? TitleEn { get; set; }

        [Display(Name = "التعليق العربي")]
        public string? CaptionAr { get; set; }

        [Display(Name = "التعليق الإنجليزي")]
        public string? CaptionEn { get; set; }

        [Required]
        public int AlbumId { get; set; }
    }
}
