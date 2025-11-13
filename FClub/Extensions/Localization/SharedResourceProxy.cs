using FClub.Application.Common;
using FClub.Domain.Common;
using Microsoft.Extensions.Localization;

namespace FClub.Extensions.Localization
{
    public class SharedResourceProxy : ISharedResourceProxy
    {
        private readonly IStringLocalizer<SharedResource> _localizer;

        public SharedResourceProxy(IStringLocalizer<SharedResource> localizer)
        {
            _localizer = localizer;
        }

        public string GetString(string key)
        {
            return _localizer[key];
        }
    }
}
