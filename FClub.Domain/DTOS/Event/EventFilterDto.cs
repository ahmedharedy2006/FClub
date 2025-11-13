using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Event
{
    public class EventFilterDto
    {
        public EventType? EventType { get; set; }
        public string? Location { get; set; }
        public string? AgeGroup { get; set; }
        public DateTime? StartDateFrom { get; set; }
        public DateTime? StartDateTo { get; set; }
        public string? SearchTerm { get; set; }
        public string LanguageCode { get; set; } = "ar"; // اللغة الافتراضية

        [Range(1, 100, ErrorMessage = "حجم الصفحة يجب أن يكون بين 1 و 100")]
        public int PageSize { get; set; } = 10;

        [Range(1, int.MaxValue, ErrorMessage = "رقم الصفحة يجب أن يكون أكبر من 0")]
        public int PageNumber { get; set; } = 1;

        public string SortBy { get; set; } = "StartDate";
        public bool SortDescending { get; set; } = true;
    }
}
