using FClub.Domain.DTOS.ContactUs;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Domain.DTOS.FrontEnd
{
    public class TopBarInfoDto
    {
        public string Phone { get; set; }
        public string Email { get; set; }
        public string LanguageText { get; set; }
        public string LanguageLink { get; set; }
        public string ShareText { get; set; }
        public SocialMediaDto SocialMedia { get; set; }
    }
}
