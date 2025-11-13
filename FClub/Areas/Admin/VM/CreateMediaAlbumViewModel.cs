using FClub.Domain.DTOS.MediaCenter;
using System.ComponentModel.DataAnnotations;

namespace FClub.Areas.Admin.VM
{
    public class CreateMediaAlbumViewModel : CreateMediaAlbumDto
    {
        [DataType(DataType.Upload)]
        public IFormFile? CoverImageFile { get; set; }
    }
}
