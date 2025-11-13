using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.Section;

namespace FClub.Areas.Public.VM
{
    public class HomeViewModell : LayoutViewModel
    {
        public MediaAlbumDto SliderAlbum { get; set; }
        public List<CourseDto> LatestCourses { get; set; } = new List<CourseDto>();
        public List<EventDto> LatestEvents { get; set; } = new List<EventDto>();
        public List<SectionDto> LatestNews { get; set; } = new List<SectionDto>();
        public List<MediaAlbumDto> PhotoGallery { get; set; } = new List<MediaAlbumDto>();
        public SectionDto AboutUs { get; set; }= new();
    }
}
