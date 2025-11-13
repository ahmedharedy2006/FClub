using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.Videos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.RazorPages;
using Microsoft.AspNetCore.Mvc.Rendering;
using System.Threading.Tasks;

namespace FClub.Areas.Admin.Controllers
{

    [Area("Admin")]
    [Authorize]
    public class VideosController : Controller
        {
            private readonly IVideoService _videoService;
            private readonly ILogger<VideosController> _logger;

            public VideosController(IVideoService videoService, ILogger<VideosController> logger)
            {
                _videoService = videoService;
                _logger = logger;
            }

        // GET: Videos
        public async Task<IActionResult> Index(int pageNumber = 1, int pageSize = 10)
        {
            var videos = await _videoService.GetAllVideosAsync(pageNumber, pageSize);
            ViewData["Section"] = "Videos";


            if (videos == null || !videos.Items.Any())
            {
                ViewBag.Message = "No videos found.";
                return View(new PagedResult<VideoDto>());
            }

            return View(videos);
        }

        // GET: Videos/Details/5
        public async Task<IActionResult> Details(int id)
            {
                try
                {
                    if (id <= 0)
                    {
                        TempData["Error"] = "Invalid video ID.";
                        return RedirectToAction(nameof(Index));
                    }

                    var video = await _videoService.GetVideoByIdAsync(id);

                    if (video == null)
                    {
                        TempData["Error"] = "Video not found.";
                        return RedirectToAction(nameof(Index));
                    }

                    return View(video);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading video details for ID: {VideoId}", id);
                    TempData["Error"] = "An error occurred while loading video details.";
                    return RedirectToAction(nameof(Index));
                }
            }
        [Authorize(Policy = Policies.Media.Upload)]

        // GET: Videos/Create
        public IActionResult Create()
            {
                try
                {
                ViewData["Section"] = "Videos";

                _logger.LogInformation("Loading video creation page");
                    return View();
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading video creation page");
                    TempData["Error"] = "An error occurred while loading the creation page.";
                    return RedirectToAction(nameof(Index));
                }
            }
        [Authorize(Policy = Policies.Media.Upload)]

        // POST: Videos/Create
        [HttpPost]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> Create(CreateVideoDto createDto)
            {
                try
                {
                    _logger.LogInformation("Attempting to create new video");

                    if (!ModelState.IsValid)
                    {
                        _logger.LogWarning("Create video: Model state is invalid");
                        foreach (var error in ModelState.Values.SelectMany(v => v.Errors))
                        {
                            _logger.LogWarning("Model error: {Error}", error.ErrorMessage);
                        }
                        return View(createDto);
                    }

                    var result = await _videoService.CreateVideoAsync(createDto);

                    if (!result.IsSuccess)
                    {
                        _logger.LogWarning("Failed to create video: {Message}", result.Message);
                        TempData["Error"] = result.Message;
                        return View(createDto);
                    }

                    _logger.LogInformation("Successfully created video with ID: {VideoId}", result.Data.Id);
                    TempData["Success"] = "Video created successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error creating video");
                    TempData["Error"] = "An unexpected error occurred while creating the video.";
                    return View(createDto);
                }
            }
        [Authorize(Policy = Policies.Media.Delete)]

        // GET: Videos/Edit/5
        public async Task<IActionResult> Edit(int id)
            {
                try
                {
                    if (id <= 0)
                    {
                        TempData["Error"] = "Invalid video ID.";
                        return RedirectToAction(nameof(Index));
                    }

                    var video = await _videoService.GetVideoByIdAsync(id);

                    if (video == null)
                    {
                        TempData["Error"] = "Video not found.";
                        return RedirectToAction(nameof(Index));
                    }

                    // Convert VideoDto to UpdateVideoDto for the edit form
                    var updateDto = new UpdateVideoDto
                    {
                        Url = video.Url,
                        TitleAr = video.TitleAr,
                        TitleEn = video.TitleEn
                    };

                    ViewBag.VideoId = id;
                    return View(updateDto);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading video edit page for ID: {VideoId}", id);
                    TempData["Error"] = "An error occurred while loading the edit page.";
                    return RedirectToAction(nameof(Index));
                }
            }

            // POST: Videos/Edit/5
            [HttpPost]
        [Authorize(Policy = Policies.Media.Delete)]

        [ValidateAntiForgeryToken]
            public async Task<IActionResult> Edit(int id, UpdateVideoDto updateDto)
            {
                try
                {
                    _logger.LogInformation("Attempting to update video with ID: {VideoId}", id);

                    if (id <= 0)
                    {
                        TempData["Error"] = "Invalid video ID.";
                        return RedirectToAction(nameof(Index));
                    }

                    if (!ModelState.IsValid)
                    {
                        _logger.LogWarning("Update video: Model state is invalid for video ID: {VideoId}", id);
                        ViewBag.VideoId = id;
                        return View(updateDto);
                    }

                    var result = await _videoService.UpdateVideoAsync(id, updateDto);

                    if (!result.IsSuccess)
                    {
                        _logger.LogWarning("Failed to update video {VideoId}: {Message}", id, result.Message);
                        TempData["Error"] = result.Message;
                        ViewBag.VideoId = id;
                        return View(updateDto);
                    }

                    _logger.LogInformation("Successfully updated video with ID: {VideoId}", id);
                    TempData["Success"] = "Video updated successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error updating video with ID: {VideoId}", id);
                    TempData["ErrorMessage"] = "An unexpected error occurred while updating the video.";
                    ViewBag.VideoId = id;
                    return View(updateDto);
                }
            }
        [Authorize(Policy = Policies.Media.Delete)]

        // GET: Videos/Delete/5
        public async Task<IActionResult> Delete(int id)
            {
                try
                {
                    if (id <= 0)
                    {
                        TempData["Error"] = "Invalid video ID.";
                        return RedirectToAction(nameof(Index));
                    }

                    var video = await _videoService.GetVideoByIdAsync(id);

                    if (video == null)
                    {
                        TempData["Error"] = "Video not found.";
                        return RedirectToAction(nameof(Index));
                    }

                    return View(video);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error loading video delete confirmation page for ID: {VideoId}", id);
                    TempData["Error"] = "An error occurred while loading the delete confirmation page.";
                    return RedirectToAction(nameof(Index));
                }
            }
        [Authorize(Policy = Policies.Media.Delete)]

        // POST: Videos/Delete/5
        [HttpPost, ActionName("Delete")]
            [ValidateAntiForgeryToken]
            public async Task<IActionResult> DeleteConfirmed(int id)
            {
                try
                {
                    _logger.LogInformation("Attempting to delete video with ID: {VideoId}", id);

                    if (id <= 0)
                    {
                        TempData["Error"] = "Invalid video ID.";
                        return RedirectToAction(nameof(Index));
                    }

                    var result = await _videoService.DeleteVideoAsync(id);

                    if (!result.IsSuccess)
                    {
                        _logger.LogWarning("Failed to delete video {VideoId}: {Message}", id, result.Message);
                        TempData["Error"] = result.Message;
                        return RedirectToAction(nameof(Delete), new { id });
                    }

                    _logger.LogInformation("Successfully deleted video with ID: {VideoId}", id);
                    TempData["Success"] = "Video deleted successfully!";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error deleting video with ID: {VideoId}", id);
                    TempData["Error"] = "An unexpected error occurred while deleting the video.";
                    return RedirectToAction(nameof(Delete), new { id });
                }
            }

            // AJAX: Check if video exists
            [HttpPost]
            public async Task<JsonResult> CheckVideoExists(string url, int? id)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(url))
                    {
                        return Json(new { exists = false });
                    }

                    var videos = await _videoService.GetAllVideosAsync();
                    var exists = videos.Items.Any(v =>
                        v.Url.Equals(url, StringComparison.OrdinalIgnoreCase) &&
                        v.Id != id);

                    return Json(new { exists = exists });
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error checking if video exists with URL: {Url}", url);
                    return Json(new { exists = false });
                }
            }

            // Search functionality
            public async Task<IActionResult> Search(string searchTerm)
            {
                try
                {
                    if (string.IsNullOrWhiteSpace(searchTerm))
                    {
                        return RedirectToAction(nameof(Index));
                    }

                    var videos = await _videoService.SearchVideosAsync(searchTerm);
                    ViewBag.SearchTerm = searchTerm;

                    return View("Index", videos);
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error searching videos with term: {SearchTerm}", searchTerm);
                    TempData["Error"] = "An error occurred while searching videos.";
                    return RedirectToAction(nameof(Index));
                }
            }
        }
    
}
