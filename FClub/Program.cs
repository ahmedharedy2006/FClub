using AutoMapper;
using FClub;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Mapping;
using FClub.Application.Services.Account;
using FClub.Application.Services.Albums;
using FClub.Application.Services.ContactUs;
using FClub.Application.Services.ContactUsForm;
using FClub.Application.Services.Course;
using FClub.Application.Services.Event;
using FClub.Application.Services.MediaCenter;
using FClub.Application.Services.News;
using FClub.Application.Services.Policy;
using FClub.Application.Services.Role;
using FClub.Application.Services.Sections;
using FClub.Application.Services.Slider;
using FClub.Application.Services.User;
using FClub.Application.Services.Video;
using FClub.Areas.Public.Service;
using FClub.Domain.Common;
using FClub.Extensions;
using FClub.Extensions.Identity;
using FClub.Extensions.Localization;
using FClub.Infrastructure.Data;
using FClub.Infrastructure.Identity;
using FClub.Infrastructure.Repositories;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc.Infrastructure;
using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Options;
using System.Globalization;
using static System.Formats.Asn1.AsnWriter;

var builder = WebApplication.CreateBuilder(args);

// Add services to the container.
//builder.Services.AddControllersWithViews();
//localization
builder.Services.AddControllersWithViews()
    .AddViewLocalization(LanguageViewLocationExpanderFormat.Suffix)
    .AddDataAnnotationsLocalization(options =>
    {
        options.DataAnnotationLocalizerProvider = (type, factory) =>
            factory.Create(typeof(SharedResource));
    });

builder.Services.AddLocalization(options =>
{
    options.ResourcesPath = "Resources";
});
builder.Services.AddScoped<ISharedResourceProxy, SharedResourceProxy>();

builder.Services.AddSingleton<IStringLocalizerFactory, ResourceManagerStringLocalizerFactory>();
builder.Services.AddTransient<IStringLocalizer<SharedResource>, StringLocalizer<SharedResource>>();
builder.Services.AddScoped<IAppLocalizer, AppLocalizer>();
builder.Services.AddAutoMapper(typeof(FClub.Application.Mapping.UserProfile).Assembly);
builder.Services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
builder.Services.AddScoped<IUserService, UserService>();
builder.Services.AddScoped<ISectionRepository, SectionRepository>();
builder.Services.AddScoped<IEventRepository, EventRepository>();
builder.Services.AddScoped<IAlbumRepository, AlbumRepository>();
builder.Services.AddScoped<IEventService, EventService>();
builder.Services.AddScoped<IAlbumService, AlbumService>();
builder.Services.AddScoped<IContactUsRepository, ContactUsRepository>();
builder.Services.AddScoped<IContactUsService, ContactUsService>();
builder.Services.AddScoped<IAccountService, AccountService>();
builder.Services.AddScoped<ICurrentUserService, CurrentUserService>();
builder.Services.AddScoped<IPolicyService, PolicyService>();
builder.Services.AddScoped<IRoleService, RoleService>();
builder.Services.AddScoped<IPolicyService, PolicyService>();
builder.Services.AddScoped<INewsService, NewsService>();
builder.Services.AddScoped<ISectionService, SectionService>();
builder.Services.AddScoped<ISliderService, SliderService>();
builder.Services.AddScoped<ISliderRepository, SliderRepository>();
builder.Services.AddScoped<ICourseService, CourseService>();
builder.Services.AddScoped<ICourseRepository, CourseRepository>();
builder.Services.AddScoped<MemoryCache>();
builder.Services.AddScoped<IVideoRepository, VideoRepository>();
builder.Services.AddScoped<IVideoService, VideoService>();
builder.Services.AddScoped(typeof(IRepository<,>), typeof(Repository<,>));
builder.Services.AddScoped<IMediaService, MediaService>();
builder.Services.AddScoped<IMediaRepository, MediaRepository>();
builder.Services.AddScoped<IContactFormService, ContactFormService>();
builder.Services.AddScoped<ILayoutService, LayoutService>();
builder.Services.AddScoped<IHomeService, HomeService>();
builder.Services.AddSingleton<IHttpContextAccessor, HttpContextAccessor>();
builder.Services.AddSingleton<IActionContextAccessor, ActionContextAccessor>();
builder.Services.AddScoped<LanguageHelper>();

var supportedCultures = new[]
{
    new CultureInfo("en"),
    new CultureInfo("ar")
};
builder.Services.Configure<RequestLocalizationOptions>(options =>
{
    options.DefaultRequestCulture = new RequestCulture("en");
    options.SupportedCultures = supportedCultures;
    options.SupportedUICultures = supportedCultures;
    options.FallBackToParentCultures = true;
    options.FallBackToParentUICultures = true;
    options.RequestCultureProviders.Insert(0, new CookieRequestCultureProvider());

    options.RequestCultureProviders = new List<IRequestCultureProvider>
    {
        new QueryStringRequestCultureProvider(),
        new CookieRequestCultureProvider(),
        new AcceptLanguageHeaderRequestCultureProvider()
    };
});

//identity
builder.Services.AddDbContext<AppDbContext>(option =>
    option.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

builder.Services.AddIdentity<Admin, IdentityRole>()
    .AddDefaultTokenProviders() // ⚠️ هذا السطر مهم
    .AddEntityFrameworkStores<AppDbContext>();
builder.Services.Configure<IdentityOptions>(option =>
{
    option.Password.RequiredLength = 6;
});

builder.Services.AddApplicationPolicies();


//
var app = builder.Build();

// Configure the HTTP request pipeline.
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("Public/Home/Error");
    // The default HSTS value is 30 days. You may want to change this for production scenarios, see https://aka.ms/aspnetcore-hsts.
    app.UseHsts();
}
var locOptions = app.Services.GetRequiredService<IOptions<RequestLocalizationOptions>>();
app.UseRequestLocalization(locOptions.Value);
FClub.Domain.Common.ServiceLocator.ServiceProvider = app.Services;


app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();
app.UseAuthentication();

app.UseAuthorization();

using (var scope = app.Services.CreateScope())
{
    await scope.ServiceProvider.InitializeRolesAndPoliciesAsync();
}
app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Home}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{area=Public}/{controller=Home}/{action=Index}/{id?}");

//app.MapControllerRoute(
//    name: "default",
//    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
