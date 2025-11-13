using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.MediaCenter;
using FClub.Application.Services.Video;
using FClub.Areas.Public.Service;
using FClub.Areas.Public.VM;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.Enums;
using Microsoft.AspNetCore.Mvc;
using System.Drawing.Printing;

namespace FClub.Areas.Public.Controllers
{
    [Area("Public")]

    public class MediaCenterController : BaseController
    {
        private readonly IContactUsService _contactUsService;
        private readonly IMediaService _mediaService;
        private readonly IVideoService _videoService;
        private readonly IAppLocalizer _localizer;
        private readonly ILayoutService _layoutService;

        public MediaCenterController(IContactUsService contactUsService , IMediaService mediaService, IVideoService videoService, ILayoutService layoutService) : base(layoutService)
        {
            _mediaService = mediaService;
            _contactUsService = contactUsService;
            _videoService = videoService;
            _layoutService = layoutService;
        }
        // صفحة تفاصيل الألبوم
        public async Task<IActionResult> Details(int id)
        {
            try
            {
                var albumResult = await _mediaService.GetAlbumWithMediaAsync(id);
                

                if (albumResult== null)
                {
                    TempData["Error"] = "Album not found";
                    return RedirectToAction(nameof(Index));
                }

                // الحصول على بيانات الـ Layout
                var layoutData = await GetLayoutDataAsync();

                var model = new AlbumDetailsViewModel
                {
                    Album = albumResult,
                    TopBarInfo = layoutData.TopBarInfo,
                    ContactSection = layoutData.ContactSection,
                    LastAlbums = await _mediaService.GetLatestAlbumsAsync(6)
                };

                return View(model);
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Error loading album";
                return RedirectToAction(nameof(Index));
            }
        }
        public async Task <IActionResult> Index()
        {
            try
            {


                var viewModel = new MediaCenterViewModel
                {
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
                    

                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log error
                var emptyViewModel = new MediaCenterViewModel
                {
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
                   

                };
                return View(emptyViewModel);
            }
        }

        public async Task<IActionResult> PhotoGallery(int page = 1, int pageSize = 12)
        {
            try
            
            {

                var albums = await _mediaService.GetPaginatedAlbumsByTypeAsync(MediaType.Image, page, pageSize);

                var viewModel = new PhotoGalleryViewModel
                {
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
                    Albums = albums,
                    MediaType = MediaType.Image
                   

                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                // Log error
                var emptyViewModel = new HomeViewModel
                {
                    ContactSection = await _contactUsService.GetContactUsAsync(),
                    TopBarInfo = await _contactUsService.GetTopBarInfoAsync(),
                    PhotoGallery = new PhotoGalleryViewModel
                    {
                        Albums = new PagedResultN<MediaAlbumDto>(),
                        MediaType = MediaType.Image,
                    }

                };
                return View(emptyViewModel);
            }
            
        }
        public async Task<IActionResult> VideoGallery(int pageNumber = 1, int pageSize = 8)

        
        {
            try
            {
                var videosResult = await _videoService.GetAllVideosAsync(pageNumber, pageSize);
                var contactSection = await _contactUsService.GetContactUsAsync();
                var topBarInfo = await _contactUsService.GetTopBarInfoAsync();

                var viewModel = new VideoGalleryViewModel
                {
                    Videos = videosResult,
                    ContactSection = contactSection,
                    TopBarInfo = topBarInfo,
                    CurrentPage = videosResult.PageNumber,
                    PageSize = pageSize
                };

                return View(viewModel);
            }
            catch (Exception ex)
            {
                TempData["Error"] = _localizer["FailedToLoadVideos"];
                return RedirectToAction("Index", "Home");
            }

        }
    }
}
