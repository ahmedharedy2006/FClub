using FClub.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace FClub.Areas.Admin.VM
{
    public class UpdateMediaAlbumpropViewModel
    {
        public int Id { get; set; }

        [StringLength(200, ErrorMessage = "العنوان يجب أن لا يتجاوز 200 حرف")]
        public string? Title { get; set; }

        public string? Description { get; set; }

        public MediaType Type { get; set; } = MediaType.Image;

        public string? CoverImageUrl { get; set; }

        [DataType(DataType.Date)]
        public DateTime? AlbumDate { get; set; }

        [Required(ErrorMessage = "ترتيب العرض مطلوب")]
        [Range(0, int.MaxValue, ErrorMessage = "ترتيب العرض يجب أن يكون رقم موجب")]
        public int DisplayOrder { get; set; }

        public bool IsActive { get; set; } = true;
    }
}
