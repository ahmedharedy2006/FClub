using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Course
{
    // CreateCourseDto.cs
    public class CreateCourseDto
    {
       

 

        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        public DateTime StartDate { get; set; }

        [Required(ErrorMessage = "تاريخ النهاية مطلوب")]
        public DateTime EndDate { get; set; }


        public string? AttachmentPath { get; set; }

        public string? CoverImageUrl { get; set; }
        public List<CreateCourseTranslationDto> Translations { get; set; } = new();
    }
}
