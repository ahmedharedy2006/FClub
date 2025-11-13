using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.FrontEnd;

namespace FClub.Areas.Public.VM
{
    public class CoursesViewModel:LayoutViewModel
    {
        public PagedResultN<CourseDto> Courses { get; set; }

    }
}
