using FClub.Domain.DTOS.Section;

namespace FClub.Areas.Admin.VM
{
    public class UpdateSectionDtoViewModel : UpdateSectionDto
    {
        public IFormFile? ImageFile { get; set; }
        public bool RemoveImage { get; set; }
    }

}
