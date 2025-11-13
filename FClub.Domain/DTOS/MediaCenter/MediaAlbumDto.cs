using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.MediaCenter
{
    public class MediaAlbumDto
    {
        public int Id { get; set; }
        public string? CoverImageUrl { get; set; }
        public DateTime? AlbumDate { get; set; }
        public MediaType Type { get; set; }
        public bool IsActive { get; set; } = true;
        public string? Title {  get; set; }
        public string? TitleAr { get; set; }

        public int? DisplayOrder { get; set; }
        public DateTime CreatedAt { get; set; }
        public DateTime? UpdatedAt { get; set; }
        public List<MediaDto> MediaItems { get; set; } = new List<MediaDto>();
    }

}
