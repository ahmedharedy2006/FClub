using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Event
{
    public class EventSearchModel
    {
        public string? SearchTerm { get; set; }
        public int? Year { get; set; }
        public EventType? EventType { get; set; }
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 9;
    }
}
