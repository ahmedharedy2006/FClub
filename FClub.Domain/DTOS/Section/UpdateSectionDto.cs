using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Section
{
    public class UpdateSectionDto
    {
        public string? ImageUrl { get; set; }

        [Required]
        public SectionType Category { get; set; }


        [Required]
        public List<SectionTranslationDto> Translations { get; set; } = new List<SectionTranslationDto>();
        // إضافة خصائص مساعدة للتحقق من الصحة على العميل
        //public SectionTranslationDto EnglishTranslation =>
        //    Translations?.FirstOrDefault(t => t.LanguageCode == "en") ?? new SectionTranslationDto();

        //public SectionTranslationDto ArabicTranslation =>
        //    Translations?.FirstOrDefault(t => t.LanguageCode == "ar") ?? new SectionTranslationDto();
    }

}
