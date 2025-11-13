using FClub.Application.Common;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;

namespace FClub.Areas.Public.VM
{

    public class PhotoGalleryViewModel:LayoutViewModel
    {
        public PagedResultN<MediaAlbumDto> Albums { get; set; }
        public MediaType MediaType { get; set; } = MediaType.Image;
    }
}
