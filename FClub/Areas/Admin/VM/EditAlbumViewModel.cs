using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;

namespace FClub.Areas.Admin.VM
{
    public class EditAlbumViewModel
    {
        public UpdateMediaAlbumDto Album { get; set; }
        public List<MediaDto> MediaItems { get; set; }
        public int AlbumId { get; set; }
        public string AlbumTitle { get; set; }
        public MediaType AlbumType { get; set; }
    }
}
