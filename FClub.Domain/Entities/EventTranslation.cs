using FClub.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class EventTranslation : TranslationBase
    {
        public int EventId { get; set; }
        public Event Event { get; set; } = null!;

        public string Location { get; set; } = string.Empty;

        public string AgeGroup { get; set; } = string.Empty;
       
    }
}
