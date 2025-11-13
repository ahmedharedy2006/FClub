using FClub.Domain.DTOS.Section;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.News
{
    public class CreateNewsDto
    {
        public string? ImageUrl { get; set; }

        public SectionType Category { get; set; } =SectionType.News;


        public List<SectionTranslationDto> Translations { get; set; } = new List<SectionTranslationDto>();
    }
}
