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
    public class UpdateEventDto
    {
        [Required(ErrorMessage = "نوع الفعالية مطلوب")]
        public EventType EventType { get; set; }

        public int MediaCount { get; set; }


        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime EndDate { get; set; }



        // ملف مرفق اختياري للتحديث
        public string? AttachmentPath { get; set; }

        // حقل للإشارة إلى حذف الملف المرفق الحالي
        public bool DeleteCurrentAttachment { get; set; }

        // الترجمات (يجب أن تحتوي على ترجمة واحدة على الأقل)
        [Required(ErrorMessage = "الترجمات مطلوبة")]
        [MinLength(1, ErrorMessage = "يجب إضافة ترجمة واحدة على الأقل")]
        public List<UpdateEventTranslationDto> Translations { get; set; } = new List<UpdateEventTranslationDto>();

        public List<CreateMediaAlbumDto>? MediaAlbums { get; set; }

        // للإشارة إلى حذف الألبومات الحالية
        public bool DeleteCurrentAlbums { get; set; }
    }
}
