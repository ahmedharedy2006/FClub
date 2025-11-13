using FClub.Domain.DTOS.Album;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Section
{
    public class SectionDto
    {
        public int Id { get; set; }
        public string? ImageUrl { get; set; }
        public SectionType Category { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public DateTime? DeletedAt { get; set; }

        // الترجمات
        public List<SectionTranslationDto> Translations { get; set; } = new List<SectionTranslationDto>();

        // الألبومات
        public List<AlbumDto> Albums { get; set; } = new List<AlbumDto>();
    }
}
