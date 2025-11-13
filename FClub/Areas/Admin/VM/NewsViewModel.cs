using System.ComponentModel.DataAnnotations;

namespace FClub.Areas.Admin.VM
{
    public class NewsViewModel
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يمكن أن يتجاوز 200 حرف")]
        public string Title { get; set; }

        [Required(ErrorMessage = "المحتوى مطلوب")]
        public string Content { get; set; }

        [StringLength(500, ErrorMessage = "الوصف لا يمكن أن يتجاوز 500 حرف")]
        public string Description { get; set; }

        public string ImageUrl { get; set; }

        [Display(Name = "صورة الخبر")]
        public IFormFile ImageFile { get; set; }

        [Display(Name = "مفعل")]
        public bool IsActive { get; set; } = true;

        [Display(Name = "تاريخ النشر")]
        public DateTime PublishDate { get; set; } = DateTime.Now;

        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
    }

}
