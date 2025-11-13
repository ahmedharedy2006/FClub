using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Event
{
    public class EventDto
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "نوع الفعالية مطلوب")]
        public EventType EventType { get; set; }

       

        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime StartDate { get; set; }
        [Required(ErrorMessage = "تاريخ البداية مطلوب")]
        [DataType(DataType.Date)]
        public DateTime Enddate { get; set; }
        [NotMapped]
        public int TotalDays => (Enddate - StartDate).Days;


        public string? AttachmentPath { get; set; }

        public List<MediaAlbumDto> MediaAlbums { get; set; } = new List<MediaAlbumDto>();



        // الترجمات
        public List<EventTranslationDto> Translations { get; set; } = new List<EventTranslationDto>();

        [NotMapped]
        public string FormattedStartDate => StartDate.ToString("yyyy/MM/dd");
        [NotMapped]
        public string FormattedEndDate => Enddate.ToString("yyyy/MM/dd");

        [NotMapped]
        [Display(Name = "ملف مرفق")]
        public bool HasAttachment => !string.IsNullOrEmpty(AttachmentPath);
        [NotMapped]
        public int MediaAlbumsCount => MediaAlbums?.Count ?? 0;

        [NotMapped]
        public bool HasMediaAlbums => MediaAlbums?.Any() == true;
    }

}
