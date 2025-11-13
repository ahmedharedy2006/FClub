using FClub.Application.Contracts.Interfaces;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Extensions;
using System.Globalization;
using System.Security.Policy;

namespace FClub.Areas.Public.Service
{
    public class LayoutService : ILayoutService
    {
        private readonly IContactUsService _contactUsService;
        private readonly IConfiguration _configuration;
        private readonly LanguageHelper _languageHelper;

        public LayoutService(IContactUsService contactUsService, LanguageHelper languageHelper)
        {
            _contactUsService = contactUsService;
            _languageHelper= languageHelper;
        }

        public async Task<LayoutViewModel> GetLayoutDataAsync()
        {
            // هنا يمكن جلب البيانات من قاعدة البيانات أو الـ configuration
            return new LayoutViewModel
            {
                TopBarInfo = await _contactUsService.GetTopBarInfoAsync() ?? new TopBarInfoDto
                {
                    Phone = _configuration["Contact:Phone"] ?? "+971 9 222 0191",
                    Email = _configuration["Contact:Email"] ?? "info@fujairahscienceclub.ae",
                    LanguageLink = _languageHelper.GenerateLanguageLink(),
                    LanguageText = _languageHelper.GetCurrentLanguageText(),
                    ShareText = "Share",
                    SocialMedia = new SocialMediaDto
                    {
                        FacebookUrl = _configuration["SocialMedia:Facebook"],
                        TwitterUrl = _configuration["SocialMedia:Twitter"],
                        YoutubeUrl = _configuration["SocialMedia:Youtube"],
                        InstagramUrl = _configuration["SocialMedia:Instagram"]
                    }
                },
                ContactSection = await _contactUsService.GetContactUsAsync() ?? new ContactUsDto
                {
                    AddressAr = "العنوان بالعربية",
                    AddressEn = "Axas 89 - Al Nijaimat - Fujairah - United Arab Emirates",
                    Email = "info@fujairahscienceclub.ae",
                    Phone1 = "+971 9 222 0191",
                    Phone2 = "+971 9 222 0192",
                    DescriptionAr = "وصف النادي...",
                    DescriptionEn = "DescriptionEn...",

                    FacebookUrl = _configuration["SocialMedia:Facebook"],
                    TwitterUrl = _configuration["SocialMedia:Twitter"],
                    YoutubeUrl = _configuration["SocialMedia:Youtube"],
                    InstagramUrl = _configuration["SocialMedia:Instagram"]
                },
            };
        }
 
    }
    
}
