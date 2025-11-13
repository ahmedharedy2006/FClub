using FClub.Application.Contracts.Interfaces;
using FClub.Areas.Public.VM;
using FClub.Domain.Enums;

namespace FClub.Areas.Public.Service
{
    public class HomeService : IHomeService
    {
        private readonly ISliderService _sliderService;
        private readonly ICourseService _courseService;
        private readonly IEventService _eventService;
        private readonly IMediaService _mediaService;
        private readonly INewsService _NewsService;
        private readonly ISectionService _sectionService;
        public HomeService(ISliderService sliderService, ICourseService courseService, IEventService eventService, IMediaService mediaService, INewsService NewsService, ISectionService sectionService)
        {
            _sliderService = sliderService;
            _courseService = courseService;
            _eventService = eventService;
            _mediaService = mediaService;
            _NewsService = NewsService;
            _sectionService = sectionService;
            
            
        }
        public async Task<HomeViewModell> GetHomeDataAsync()
        {


            try
            {

                var model = new HomeViewModell
                {
                    SliderAlbum = await _sliderService.GetOrCreateAlbumWithMediaAsync(),
                    LatestCourses = await _courseService.GetLatestCoursesAsync(8),
                    LatestEvents = _eventService.GetLatestEventsAsync().Result.Data,
                    LatestNews = await _NewsService.GetLatestSectionsAsync(),
                    PhotoGallery = await _mediaService.GetLatestAlbumsAsync(6),
                    AboutUs = await _sectionService.GetSectionByTypeAsync(SectionType.DirectorWord)

                };
                return model;

            }
            catch { return new HomeViewModell(); }

        }
    }
}
