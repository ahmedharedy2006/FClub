using AutoMapper;
using FClub.Domain.DTOS.Album;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.ContactUsForm;
using FClub.Domain.DTOS.Course;
using FClub.Domain.DTOS.Event;
using FClub.Domain.DTOS.MediaCenter;
using FClub.Domain.DTOS.News;
using FClub.Domain.DTOS.Section;
using FClub.Domain.DTOS.User;
using FClub.Domain.DTOS.User.Request;
using FClub.Domain.DTOS.User.Response;
using FClub.Domain.Entities;
using FClub.Infrastructure.Identity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Mapping
{
    public class UserProfile : Profile
    {
        public UserProfile()
        {
            // RegisterRequest to Admin
            CreateMap<RegisterRequest, Admin>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DOB))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.Createtime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.Ignore());

            // RegisterDto to Admin
            CreateMap<RegisterDto, Admin>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DOB))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.Createtime, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.Ignore());

            // Admin to UserProfileResponse
            CreateMap<Admin, UserProfileResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DOB))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePictureUrl))
                .ForMember(dest => dest.Createtime, opt => opt.MapFrom(src => src.Createtime));
            // Admin → UserResponse
            CreateMap<Admin, UserResponse>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.PhoneNumber))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
                .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePictureUrl))
                .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.Createtime))
                .ForMember(dest => dest.DateOfBirth, opt => opt.MapFrom(src => src.DOB))


                .ForMember(dest => dest.Roles, opt => opt.Ignore()); // لأنك تضيف الأدوار يدوياً في الكود


            // RegisterRequest to RegisterDto
            CreateMap<RegisterRequest, RegisterDto>()
                .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
                .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
                .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
                .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
                .ForMember(dest => dest.Password, opt => opt.MapFrom(src => src.Password))
                .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DOB))
                .ForMember(dest => dest.Phone, opt => opt.MapFrom(src => src.Phone))
                .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender));
            // UpdateUserDTO → Admin
            CreateMap<UpdateUserDTO, Admin>()
              // إزالة Ignore للسماح بالتحديث
              .ForMember(dest => dest.UserName, opt => opt.MapFrom(src => src.UserName))
              .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.Email))
              .ForMember(dest => dest.FirstName, opt => opt.MapFrom(src => src.FirstName))
              .ForMember(dest => dest.LastName, opt => opt.MapFrom(src => src.LastName))
              .ForMember(dest => dest.PhoneNumber, opt => opt.MapFrom(src => src.Phone))
              .ForMember(dest => dest.DOB, opt => opt.MapFrom(src => src.DOB))
              .ForMember(dest => dest.Createtime, opt => opt.MapFrom(src => src.CreationDate))
              .ForMember(dest => dest.Gender, opt => opt.MapFrom(src => src.Gender))
              .ForMember(dest => dest.ProfilePictureUrl, opt => opt.MapFrom(src => src.ProfilePictureUrl))
              .ForMember(dest => dest.IsActive, opt => opt.MapFrom(src => src.isActive))
              .ForAllMembers(opt => opt.Condition((src, dest, srcMember) => srcMember != null));


            CreateMap<ContactUs, ContactUsDto>();

            // من DTO إلى الكيان
            CreateMap<ContactUsDto, ContactUs>();

            CreateMap<UpdateContactUsDto, ContactUs>()
             .ForMember(dest => dest.Id, opt => opt.Ignore()) // لا يتم تعديل Id
             .ForMember(dest => dest.CreatedAt, opt => opt.Ignore()) // لو عندك خصائص من BaseEntity
             .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // من Entity إلى DTO (لو احتجت ترجع البيانات إلى واجهة المستخدم)
            CreateMap<ContactUs, UpdateContactUsDto>();


            CreateMap<Section, SectionDto>()
          .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
          .ForMember(dest => dest.Albums, opt => opt.MapFrom(src => src.Albums));

            // DTO → Entity
            CreateMap<SectionDto, Section>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
                .ForMember(dest => dest.Albums, opt => opt.MapFrom(src => src.Albums))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // ✅ أضف هذا الماب الخاص بالإنشاء
            CreateMap<CreateSectionDto, Section>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
                .ForMember(dest => dest.Albums, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Id, opt => opt.Ignore());

            // من Entity إلى DTO
            CreateMap<Section, SectionDto>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
                .ForMember(dest => dest.Albums, opt => opt.MapFrom(src => src.Albums));

            // Entity → DTO
            CreateMap<Section, SectionDto>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
                .ForMember(dest => dest.Albums, opt => opt.MapFrom(src => src.Albums));

            // DTO → Entity
            CreateMap<SectionDto, Section>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
                .ForMember(dest => dest.Albums, opt => opt.MapFrom(src => src.Albums))
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // منع التعديل على الـ Id
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            CreateMap<SectionTranslation, SectionTranslationDto>();

            // DTO → Entity
            CreateMap<SectionTranslationDto, SectionTranslation>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.SectionId, opt => opt.Ignore())
                .ForMember(dest => dest.Section, opt => opt.Ignore());

            // Entity → DTO
            CreateMap<Album, AlbumDto>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
                .ForMember(dest => dest.MediaItems, opt => opt.MapFrom(src => src.MediaItems));

            // DTO → Entity
            CreateMap<AlbumDto, Album>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations))
                .ForMember(dest => dest.MediaItems, opt => opt.MapFrom(src => src.MediaItems))
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore());

            // ContactForm -> ContactListResponse (للحصول على قائمة مختصرة)
            CreateMap<ContactForm, ContactListResponse>()
                       .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id))
                       .ForMember(dest => dest.FullName, opt => opt.MapFrom(src => src.SenderName))
                       .ForMember(dest => dest.Email, opt => opt.MapFrom(src => src.SenderEmail))
                       .ForMember(dest => dest.Subject, opt => opt.MapFrom(src => src.Subject))
                       .ForMember(dest => dest.CreatedAt, opt => opt.MapFrom(src => src.SendTime))
                       .ForMember(dest => dest.Massage, opt => opt.MapFrom(src => src.Massage));
            CreateMap<CreateContactRequest, ContactForm>()
          .ForMember(dest => dest.SenderEmail, opt => opt.MapFrom(src => src.Email))
          .ForMember(dest => dest.Massage, opt => opt.MapFrom(src => src.Message))
          .ForMember(dest => dest.SendTime, opt => opt.MapFrom(src => DateTime.UtcNow));


            CreateMap<CreateMediaAlbumDto, MediaAlbum>();
            CreateMap<MediaAlbum, MediaAlbumDto>();

            // Media mappings
            CreateMap<CreateMediaDto, Media>();
          

            CreateMap<UpdateMediaAlbumDto, MediaAlbum>()
               
            .ForMember(dest => dest.Id, opt => opt.Ignore())
            .ForMember(dest => dest.MediaItems, opt => opt.Ignore());

        CreateMap<UpdateMediaItemDto, Media>()
            .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.Id > 0 ? src.Id : 0))
            .ForMember(dest => dest.MediaAlbumId, opt => opt.Ignore())
            .ForMember(dest => dest.MediaAlbum, opt => opt.Ignore());
            CreateMap<Media, MediaDto>();

            CreateMap<SectionTranslation, SectionTranslationDto>();

            // CreateNewsDto to CreateSectionDto
            CreateMap<CreateNewsDto, CreateSectionDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));

            // UpdateSectionDto → Section
            CreateMap<UpdateSectionDto, Section>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // لا يتم تعديل الـ Id
                .ForMember(dest => dest.Albums, opt => opt.Ignore()) // عادة التحديث لا يشمل الألبومات
                .ForMember(dest => dest.CreatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.UpdatedAt, opt => opt.Ignore())
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));

            // Section → UpdateSectionDto (اختياري، لو تستخدمه في العرض)
            CreateMap<Section, UpdateSectionDto>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));


            // SectionDto → UpdateSectionDto
            CreateMap<SectionDto, UpdateSectionDto>()
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.ImageUrl))
                .ForMember(dest => dest.Category, opt => opt.MapFrom(src => src.Category))
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));

            // SectionTranslationDto → SectionTranslationDto (يُستخدم ضمن الـ mapping الداخلي)
            CreateMap<SectionTranslationDto, SectionTranslationDto>();



            // ✅ من CreateEventDto إلى Event (للإنشاء)
            CreateMap<CreateEventDto, Event>()
                .ForMember(dest => dest.Id, opt => opt.Ignore()) // يترك EF يحدد الـ ID
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));

            // ✅ من UpdateEventDto إلى Event (للتحديث)
            CreateMap<UpdateEventDto, Event>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));

            // ✅ من EventTranslationDto إلى EventTranslation
            CreateMap<EventTranslationDto, EventTranslation>()
                .ForMember(dest => dest.Id, opt => opt.Ignore())
                .ForMember(dest => dest.EventId, opt => opt.Ignore())
                .ForMember(dest => dest.Event, opt => opt.Ignore());

            // ✅ من Event إلى EventDto (لعرض البيانات)
            CreateMap<Event, EventDto>()
                .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));

            // ✅ من EventTranslation إلى EventTranslationDto
            CreateMap<EventTranslation, EventTranslationDto>();
            
            CreateMap<EventDto, UpdateEventDto>()
    .ForMember(dest => dest.AttachmentPath, opt => opt.MapFrom(src => src.AttachmentPath))
    .ForMember(dest => dest.DeleteCurrentAttachment, opt => opt.Ignore()) // المستخدم يحددها من الـ form
    .ForMember(dest => dest.Translations, opt => opt.MapFrom(src => src.Translations));
            CreateMap<Event, EventInfoDto>()
          .ForMember(dest => dest.Title, opt => opt.MapFrom(src =>
              src.Translations.OrderBy(t => t.LanguageCode).FirstOrDefault().Title ?? "بدون عنوان"));




            CreateMap<CreateCourseDto, Course>();
            CreateMap<UpdateCourseDto, Course>();
            CreateMap<Course, CourseDto>();
            CreateMap<CourseTranslation, CourseTranslationDto>();
            CreateMap<CreateCourseTranslationDto, CourseTranslation>();
            CreateMap<UpdateCourseTranslationDto, CourseTranslation>();
            CreateMap<CreateMediaDto, Media>();
            CreateMap<Media, MediaDto>();

        }
    }
}
