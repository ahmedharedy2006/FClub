using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Course
{
    // CreateCourseTranslationDto.cs
    public class CreateCourseTranslationDto
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public string LanguageCode { get; set; }
        public string Specialization { get; set; }
        public string Location { get; set; }
    }
}
