using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class Course
    {
        [Key]
        public int Id { get; set; }

      



        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        [Display(Name = "تاريخ البداية")]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "تاريخ النهائيه مطلوب")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }



        // إضافة ملف PDF المرفق
        public string? AttachmentPath { get; set; }


        public string? CoverImageUrl {  get; set; }

        // علاقة واحدة إلى many مع الترجمات
        public virtual ICollection<CourseTranslation> Translations { get; set; } = new List<CourseTranslation>();
        // علاقة واحدة إلى many مع ألبومات الوسائط

        //public virtual ICollection<MediaAlbum> MediaAlbums { get; set; } = new List<MediaAlbum>();


        [NotMapped]
        public string FormattedStartDate => StartDate.ToString("yyyy/MM/dd");

      
    }
}
