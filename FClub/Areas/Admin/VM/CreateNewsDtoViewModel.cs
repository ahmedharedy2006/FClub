using FClub.Domain.DTOS.News;
using System.ComponentModel.DataAnnotations;

namespace FClub.Areas.Admin.VM
{

    public class CreateNewsDtoViewModel : CreateNewsDto
    {
        [Required(ErrorMessage = "الصورة مطلوبة")]
        public IFormFile ImageFile { get; set; }
    }
}
