using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Course
{
    // UpdateCourseTranslationDto.cs
    public class UpdateCourseTranslationDto
    {
        public int Id { get; set; }
        public string LanguageCode { get; set; }
        public string Title { get; set; }
        public string Description { get; set; }
        public string Specialization { get; set; } = string.Empty;
        public string Location { get; set; } = string.Empty;
    }
}
