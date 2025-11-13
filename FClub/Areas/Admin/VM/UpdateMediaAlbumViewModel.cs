using FClub.Domain.DTOS.MediaCenter;
using System.ComponentModel.DataAnnotations;

namespace FClub.Areas.Admin.VM
{
    public class UpdateMediaAlbumViewModel : UpdateMediaAlbumDto
    {
        [DataType(DataType.Upload)]
        public IFormFile? CoverImageFile { get; set; }
    }
}
