using FClub.Domain.DTOS.MediaCenter;

namespace FClub.Areas.Public.VM
{
    public class AlbumDetailsViewModel : LayoutViewModel
    {
        public MediaAlbumDto Album { get; set; } = new();
        public List<MediaAlbumDto> LastAlbums { get; set; } = new();
    }
}
