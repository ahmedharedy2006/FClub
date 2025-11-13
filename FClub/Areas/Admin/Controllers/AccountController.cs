//using FClub.Application.Common;
//using FClub.Application.Contracts.Interfaces;
//using FClub.Domain.DTOS.User.Request;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Identity;
//using Microsoft.AspNetCore.Mvc;
//using System.Globalization;

//namespace FClub.Areas.Admin.Controllers
//{
//    [Area("Admin")]
//    //[Route("Admin/[controller]/[action]")]

//    public class AccountController : Controller
//    {
//        private readonly IAccountService _accountService;
//        private readonly ILogger<AccountController> _logger;
//        private readonly UserManager<FClub.Infrastructure.Identity.Admin> _userManager;
//        public AccountController(IAccountService accountService, ILogger<AccountController> logger, UserManager<Infrastructure.Identity.Admin> userManager)
//        {
//            _accountService = accountService;
//            _logger = logger;
//            _userManager = userManager;
//        }

//        public IActionResult Index()
//        {
//            return View();
//        }
//        public IActionResult Login(string returnUrl = null)
//        {
//            ViewData["ReturnUrl"] = returnUrl;
//            return View(new LoginRequest());
//        }
//        // POST: /Account/Login
//        [HttpPost]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Login(LoginRequest model, string returnUrl = null)
//        {
//            try
//            {
//                if(User.Identity.IsAuthenticated)
//                {
//                    return RedirectToAction("Index", "Home", new { area = "Admin" });

//                }
//                if (!ModelState.IsValid)
//                {
//                    return View(model);
//                }

//                var result = await _accountService.SignInAsync(model);

//                if (result.IsSuccess)
//                {
//                    _logger.LogInformation("User logged in successfully.");

//                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
//                    {
//                        return Redirect(returnUrl);
//                    }

//                    return RedirectToAction("Index", "ContactUs");
//                }

//                ModelState.AddModelError(string.Empty, result.Message);
//                return View(model);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error during login.");
//                ModelState.AddModelError(string.Empty, "An error occurred during login.");
//                return View(model);
//            }
//        }
//        // GET: /Account/Register
//        [HttpGet]
//        [Authorize(Policy = Policies.User.Management)]

//        public IActionResult Register()
//        {
//            return View();
//        }

//        // POST: /Account/Register
//        [HttpPost]
//        [Authorize(Policy = Policies.User.Management)]

//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Register(RegisterRequest model)
//        {
//            try
//            {
//                if (!ModelState.IsValid)
//                {
//                    return View(model);
//                }

//                var result = await _accountService.RegisterUser(model);

//                if (result.IsSuccess)
//                {
//                    _logger.LogInformation("User registered successfully with ID: {UserId}", result.Data?.UserId);

//                    // Optionally sign in the user automatically after registration
//                    // await _accountService.SignInAsync(new LoginRequest 
//                    // { 
//                    //     login = model.Email, 
//                    //     Password = model.Password 
//                    // });

//                    TempData["SuccessMessage"] = "Registration successful! You can now login.";
//                    return RedirectToAction("Login");
//                }

//                foreach (var error in result.Errors)
//                {
//                    ModelState.AddModelError(string.Empty, error);
//                }

//                return View(model);
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error during registration.");
//                ModelState.AddModelError(string.Empty, "An error occurred during registration.");
//                return View(model);
//            }
//        }
//        // POST: /Account/Logout
//        [HttpPost]
//        [Authorize]
//        [ValidateAntiForgeryToken]
//        public async Task<IActionResult> Logout()
//        {
//            try
//            {
//                await _accountService.SignOutAsync();
//                _logger.LogInformation("User logged out successfully.");
//                return RedirectToAction("Index", "Home");
//            }
//            catch (Exception ex)
//            {
//                _logger.LogError(ex, "Error during logout.");
//                return RedirectToAction("Index", "Home");
//            }
//        }

//        // GET: /Account/AccessDenied
//        [HttpGet]
//        public IActionResult AccessDenied()
//        {
//            return View();
//        }
//        //public async Task<IActionResult> GetLastLogin()
//        //{
//        //    if (User.Identity.IsAuthenticated)
//        //    {
//        //        var user = await _userManager.GetUserAsync(User);
//        //        if (user?.LastLoginDate != null)
//        //        {
//        //            return Content(user.LastLoginDate.Value.ToString("dd / MM / yyyy - HH:mm"));
//        //        }
//        //    }
//        //    return Content("N/A");
//        //}
//        public async Task<IActionResult> GetLastLogin()
//        {
//            if (User.Identity.IsAuthenticated)
//            {
//                var user = await _userManager.GetUserAsync(User);
//                if (user?.LastLoginDate != null)
//                {
//                    var isRtl = CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;
//                    var dateString = user.LastLoginDate.Value.ToString("dd / MM / yyyy - HH:mm");

//                    return Json(new
//                    {
//                        date = dateString,
//                        prefix = isRtl ? "آخر زيارة : " : "Last Visit : ",
//                        success = true
//                    });
//                }
//            }

//            var isRtlError = CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;
//            return Json(new
//            {
//                date = "",
//                prefix = isRtlError ? "آخر زيارة : " : "Last Visit : ",
//                error = isRtlError ? "غير متاح" : "N/A",
//                success = false
//            });
//        }
//    }
//}
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.User.Request;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Localization;
using System.Globalization;

namespace FClub.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AccountController : Controller
    {
        private readonly IAccountService _accountService;
        private readonly ILogger<AccountController> _logger;
        private readonly UserManager<FClub.Infrastructure.Identity.Admin> _userManager;
        private readonly IAppLocalizer _localizer;

        public AccountController(
            IAccountService accountService,
            ILogger<AccountController> logger,
            UserManager<Infrastructure.Identity.Admin> userManager,
           IAppLocalizer localizer)
        {
            _accountService = accountService;
            _logger = logger;
            _userManager = userManager;
            _localizer = localizer;
        }

        public IActionResult Index()
        {
            return View();
        }

        public IActionResult Login(string returnUrl = null)
        {
            ViewData["ReturnUrl"] = returnUrl;
            return View(new LoginRequest());
        }

        // POST: /Account/Login
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginRequest model, string returnUrl = null)
        {
            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Index", "Home", new { area = "Admin" });
                }

                if (!ModelState.IsValid)
                {
                    return View(model);
                }

                var result = await _accountService.SignInAsync(model);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("User logged in successfully.");

                    if (!string.IsNullOrEmpty(returnUrl) && Url.IsLocalUrl(returnUrl))
                    {
                        return Redirect(returnUrl);
                    }

                    return RedirectToAction("Index", "ContactUs");
                }

                ModelState.AddModelError(string.Empty, result.Message);
                return View(model);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during login.");
                ModelState.AddModelError(string.Empty, _localizer["LoginError"]);
                return View(model);
            }
        }

        // GET: /Account/Register
        [HttpGet]
        [Authorize(Policy = Policies.User.Management)]
        public IActionResult Register()
        {
            return View();
        }

        // POST: /Account/Register
        [HttpPost]
        [Authorize(Policy = Policies.User.Management)]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(RegisterRequest model)
        {
            try
            {
                if (!ModelState.IsValid)
                {
                    var errors = ModelState.Values
                                                      .SelectMany(v => v.Errors)
                                                      .Select(e => e.ErrorMessage)
                                                      .ToList();

                    TempData["ErrorMessage"] = string.Join("<br>", errors);
                    return View(model);
                }

                var result = await _accountService.RegisterUser(model);

                if (result.IsSuccess)
                {
                    _logger.LogInformation("User registered successfully with ID: {UserId}", result.Data?.UserId);

                    TempData["SuccessMessage"] = _localizer["RegistrationSuccessful"];
                    return RedirectToAction("Login");
                }

                // عرض الأخطاء القادمة من السيرفس في TempData
                TempData["ErrorMessage"] = string.Join(",", result.Errors);
                return View(model);

            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during registration.");
                ModelState.AddModelError(string.Empty, _localizer["RegistrationError"]);
                return View(model);
            }
        }

        // POST: /Account/Logout
        [HttpPost]
        [Authorize]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout()
        {
            try
            {
                await _accountService.SignOutAsync();
                _logger.LogInformation("User logged out successfully.");
                return RedirectToAction("Index", "Home");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error during logout.");
                return RedirectToAction("Index", "Home");
            }
        }

        // GET: /Account/AccessDenied
        [HttpGet]
        public IActionResult AccessDenied()
        {
            return View();
        }

        public async Task<IActionResult> GetLastLogin()
        {
            if (User.Identity.IsAuthenticated)
            {
                var user = await _userManager.GetUserAsync(User);
                if (user?.LastLoginDate != null)
                {
                    var isRtl = CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;
                    var dateString = user.LastLoginDate.Value.ToString("dd / MM / yyyy - HH:mm");

                    return Json(new
                    {
                        date = dateString,
                        prefix = isRtl ? "آخر زيارة : " : "Last Visit : ",
                        success = true
                    });
                }
            }

            var isRtlError = CultureInfo.CurrentCulture.TextInfo.IsRightToLeft;
            return Json(new
            {
                date = "",
                prefix = isRtlError ? "آخر زيارة : " : "Last Visit : ",
                error = isRtlError ? "غير متاح" : "N/A",
                success = false
            });
        }
    }
}