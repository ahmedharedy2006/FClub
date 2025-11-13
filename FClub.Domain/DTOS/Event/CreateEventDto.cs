using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Event
{
    public class CreateEventDto
    {
        [Required(ErrorMessage = "نوع الفعالية مطلوب")]
        public EventType EventType { get; set; }



        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }


        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }

        // ملف مرفق اختياري
        public string? AttachmentPath { get; set; }

        // الترجمات (يجب أن تحتوي على ترجمة واحدة على الأقل)
        [Required(ErrorMessage = "الترجمات مطلوبة")]
        [MinLength(1, ErrorMessage = "يجب إضافة ترجمة واحدة على الأقل")]
        public List<EventTranslationDto> Translations { get; set; } = new List<EventTranslationDto>();
        public List<CreateMediaAlbumDto>? MediaAlbums { get; set; }

    }
}
