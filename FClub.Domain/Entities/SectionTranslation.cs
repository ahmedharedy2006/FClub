using FClub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class SectionTranslation : TranslationBase
    {
        public int SectionId { get; set; }
        public Section Section { get; set; } = null!;
    }
}
