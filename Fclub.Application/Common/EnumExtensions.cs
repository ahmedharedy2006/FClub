using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Common
{
    public static class EnumExtensions
    {
        public static string GetLocalizedName<TEnum>(this TEnum enumValue, IAppLocalizer localizer)
            where TEnum : Enum
        {
            var key = $"{typeof(TEnum).Name}_{enumValue}";
            return localizer[key];
        }
    }

}
