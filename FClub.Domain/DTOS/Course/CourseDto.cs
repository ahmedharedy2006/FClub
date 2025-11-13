using FClub.Domain.DTOS.MediaCenter;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Course
{
    public class CourseDto
    {
        public int Id { get; set; }
        //public string Specialization { get; set; }
        //public string CourseTitle { get; set; }
        public DateTime StartDate { get; set; }
        public DateTime EndDate { get; set; }
        //public string Location { get; set; }
        public string? CoverImageUrl { get; set; }

        public string? AttachmentPath { get; set; }
        public List<CourseTranslationDto> Translations { get; set; } = new();
        //[NotMapped]
        //public string? Specialization => Translations.FirstOrDefault()?.Specialization;

        //[NotMapped]
        //public string? Location => Translations.FirstOrDefault()?.Location;

        //[NotMapped]
        //public string? CourseTitle => Translations.FirstOrDefault()?.Title;
    }

}
