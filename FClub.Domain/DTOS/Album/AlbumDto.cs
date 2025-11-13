using FClub.Domain.DTOS.MediaFile;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Album
{
    public class AlbumDto
    {
        public int Id { get; set; }
        public EntityType EntityType { get; set; }
        public int EntityId { get; set; }
        public string? CoverImageUrl { get; set; }
        public DateTime? AlbumDate { get; set; }
        public bool IsActive { get; set; }
        public int DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<AlbumTranslationDto> Translations { get; set; } = new();
        public List<MediaItemDto> MediaItems { get; set; } = new();
    }
}
