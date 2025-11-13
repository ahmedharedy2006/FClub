using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Event
{
    public class EventTranslationDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "العنوان مطلوب")]
        [StringLength(200, ErrorMessage = "العنوان لا يمكن أن يتجاوز 200 حرف")]
        public string Title { get; set; } = string.Empty;

        [Required(ErrorMessage = "الوصف مطلوب")]
        [StringLength(5000, ErrorMessage = "الوصف لا يمكن أن يتجاوز 5000 حرف")]
        public string Description { get; set; } = string.Empty;

        [Required(ErrorMessage = "رمز اللغة مطلوب")]
        [StringLength(10, ErrorMessage = "رمز اللغة لا يمكن أن يتجاوز 10 أحرف")]
        public string LanguageCode { get; set; } = string.Empty;
        public string Location { get; set; }= string.Empty;
        public string AgeGroup {  get; set; } = string.Empty;
        public int EventId { get; set; }
    }
}
