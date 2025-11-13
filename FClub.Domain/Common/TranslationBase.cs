using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.Common
{
    public abstract class TranslationBase
    {
        public int Id { get; set; }
        public string LanguageCode { get; set; } = "en";
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
    }
}
