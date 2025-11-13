using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.ContactUsForm;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.Section;

namespace FClub.Areas.Public.VM
{
    public class HomeViewModel
    {
        public ContactUsDto? ContactSection { get; set; }
        public TopBarInfoDto? TopBarInfo { get; set; } // أضف هذا
        public string? GoogleMapUrl { get; set; } // أضف هذا
        public NewsPartialViewModel? News {get;set;}
        public CreateContactRequest? contactUs {  get; set; }
        public PhotoGalleryViewModel? PhotoGallery { get; set; }
        public SectionDto? AboutUs {  get; set; }
        public SectionDto? DirctorWord { get; set; }
        public SectionDto? Goals { get; set; }
        public MediaAlbumDto? SliderAlbum { get; set; }

    }
}
