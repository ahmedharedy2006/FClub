using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaFile;
using FClub.Domain.DTOS.MediaItem;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Slider
{
    // CreateSliderImageDto.cs
    public class CreateSliderImageDto
    {
        public string? CoverImageUrl { get; set; }
        public DateTime? AlbumDate { get; set; }
        public int? DisplayOrder { get; set; }
        public List<CreateMediaItemDto> MediaItems { get; set; } = new List<CreateMediaItemDto>();
        public List<AlbumTranslationDto> Translations { get; set; } = new List<AlbumTranslationDto>();
    }
}
