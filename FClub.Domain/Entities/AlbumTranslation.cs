using FClub.Domain.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Entities
{
    public class AlbumTranslation : TranslationBase
    {
        public int AlbumId { get; set; }
        public Album Album { get; set; } = null!;
    }
}
