using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.FrontEnd;

namespace FClub.Areas.Public.VM
{
    public class CourseDetailsViewModel:LayoutViewModel
    {
        public CourseDto Course { get; set; }
        public CourseDto PreviousCourse { get; set; }
        public CourseDto NextCourse { get; set; }
        //public ContactUsDto ContactSection { get; set; }
        //public TopBarInfoDto TopBarInfo { get; set; }
    }
}
