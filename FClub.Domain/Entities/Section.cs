using FClub.Domain.Common;
using FClub.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class Section : BaseEntity, ITranslatableEntity<SectionTranslation>
    {
        public string? ImageUrl { get; set; }
        public SectionType Category { get; set; }
  
        public bool IsActive { get; set; }=true;

        // إضافة Albums للقسم
        public ICollection<Album> Albums { get; set; } = new List<Album>();
        public ICollection<SectionTranslation> Translations { get; set; } = new List<SectionTranslation>();
    }
}
