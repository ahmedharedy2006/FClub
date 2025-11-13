using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Event
{
    public class EventListDto
    {
        public int Id { get; set; }
        public EventType EventType { get; set; }
        public string Location { get; set; } = string.Empty;
        public string AgeGroup { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public string EventDuration { get; set; } = string.Empty;
        public bool HasAttachment { get; set; }

        // الترجمة الأساسية (باللغة الافتراضية)
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;

        [NotMapped]
        public string FormattedStartDate => StartDate.ToString("yyyy/MM/dd");

        [NotMapped]
        public string EventTypeDisplay => EventType.ToString();
    }
}
