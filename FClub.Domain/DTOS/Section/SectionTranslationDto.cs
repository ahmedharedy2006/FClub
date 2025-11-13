using FClub.Domain.Common;
using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Resources;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.Section
{
    public class SectionTranslationDto
    {
        [LocalizedRequired("TitleRequired")]
        [LocalizedStringLength(200, "TitleLength")]
        public string Title { get; set; } = string.Empty;

        [LocalizedStringLength(2500, "DescriptionLength")]
        public string? Description { get; set; }

        [LocalizedRequired("LanguageCodeRequired")]
        [LocalizedStringLength(10, "LanguageCodeLength")]
        [LocalizedRegularExpression(@"^(ar|en)$", "LanguageCodeFormat")]
        public string LanguageCode { get; set; } = "ar"; // Default to Arabic
    }
}
