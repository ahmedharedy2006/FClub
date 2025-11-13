using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaFile;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Slider
{
    // SliderImageDto.cs
    public class SliderImageDto
    {
        public int Id { get; set; }
        public string? CoverImageUrl { get; set; }
        public DateTime? AlbumDate { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public List<MediaItemDto> MediaItems { get; set; } = new List<MediaItemDto>();
        public List<AlbumTranslationDto> Translations { get; set; } = new List<AlbumTranslationDto>();
    }
}
