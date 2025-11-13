using FClub.Domain.DTOS.MediaFile;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Album
{
    public class AlbumDetailDto : AlbumDto
    {
        public EntityType EntityType { get; set; }
        public int EntityId { get; set; }
        public List<MediaItemDto> MediaItems { get; set; } = new();
    }
}
