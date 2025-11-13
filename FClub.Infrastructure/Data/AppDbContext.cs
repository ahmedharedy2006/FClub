using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Identity;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace FClub.Infrastructure.Data
{
    public class AppDbContext : IdentityDbContext<Admin>
    {
        public DbSet<Section> Sections { get; set; }
        public DbSet<SectionTranslation> SectionTranslations { get; set; }
        public DbSet<Event> Events { get; set; }
        public DbSet<Course> Courses { get; set; }
        public DbSet<CourseTranslation> CourseTranslations { get; set; }


        public DbSet<Video> Videos { get; set; }

        public DbSet<EventTranslation> EventTranslations { get; set; }
        public DbSet<ContactUs> ContactUs { get; set; }
        public DbSet<Album> Albums { get; set; }
        public DbSet<AlbumTranslation> AlbumTranslations { get; set; }
        public DbSet<MediaItem> MediaItems { get; set; }
        public DbSet<ContactForm> ContactForms { get; set; }
        public DbSet<Media> Media {  get; set; }
        public DbSet<MediaAlbum> MediaAlbums { get; set; }
        //public DbSet<UserActivity> UserActivities { get; set; }
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
           modelBuilder.Entity<MediaAlbum>().HasData(
     new MediaAlbum
     {
         Id = 1,
         AlbumType = AlbumType.Slider,
         Type = MediaType.Image,
         Title = "Main Slider",
         Description = "الصور الرئيسية في واجهة الموقع",
         CoverImageUrl = "/uploads/sliders/cover.jpg",
         AlbumDate = DateTime.UtcNow,
         IsActive = true,
         DisplayOrder = 1,
         CreatedAt = DateTime.UtcNow
     }
 );
            modelBuilder.Entity<Media>().HasData(
    new Media
    {
        Id = 1,
        MediaAlbumId = 1,
        Type = MediaType.Image,
        Url = "/uploads/sliders/slider1.jpg",
        ThumbnailUrl = "/uploads/sliders/thumb_slider1.jpg",
        CaptionAr = "صورة السلايدر الأولى",
        CaptionEn="dasdasd",
        DisplayOrder = 1,
        CreatedAt = DateTime.UtcNow
    },
    new Media
    {
        Id = 2,
        MediaAlbumId = 1,
        Type = MediaType.Image,
        Url = "/uploads/sliders/slider2.jpg",
        ThumbnailUrl = "/uploads/sliders/thumb_slider2.jpg",
        CaptionAr = "صورة السلايدر الثانية",
        CaptionEn="sadasdasd",
        DisplayOrder = 2,
        CreatedAt = DateTime.UtcNow
    }
);


            modelBuilder.Entity<ContactUs>().HasData(
       new ContactUs
       {
           Id = 1,
           WebsitNameAr = "نادي الفجيرة الفني",
           WebsitNameEn = "Fujairah Art Club",
           Email = "info@fujairahartclub.ae",
           Phone1 = "+971500000001",
           Phone2 = "+971500000002",
           AddressAr = "الفجيرة، الإمارات العربية المتحدة",
           AddressEn = "Fujairah, United Arab Emirates",
           Keywords = "فنون, ثقافة, إبداع, ورش عمل",
           DescriptionAr = "نادي الفجيرة الفني مؤسسة تُعنى بتطوير المواهب الفنية وتنظيم الفعاليات الثقافية والإبداعية.",
           DescriptionEn = "dasdasdasdsadasdknaslkdnkjabsjkd.",
           GoogleMapUrl = "https://maps.google.com/?q=Fujairah+Art+Club",
           FacebookUrl = "https://facebook.com/fujairahartclub",
           TwitterUrl = "https://twitter.com/fujairahartclub",
           InstagramUrl = "https://instagram.com/fujairahartclub",
           YoutubeUrl = "https://youtube.com/@fujairahartclub",
           TikTokUrl = "https://tiktok.com/@fujairahartclub",
           LinkedInUrl = "https://linkedin.com/company/fujairahartclub",
           WorkingHours = "من الأحد إلى الخميس - 9 صباحًا حتى 6 مساءً",
           Extraconnaction = "يمكنك التواصل عبر البريد الإلكتروني أو الهاتف خلال ساعات العمل الرسمية."
              }
          );
                   modelBuilder.Entity<Section>().HasData(
             new Section
             {
                 Id = 1,
                 Category = SectionType.AboutUs,
                 ImageUrl = "/images/sections/aboutus.jpg",
             },
             new Section
             {
                 Id = 2,
                 Category = SectionType.Strategy_Goals,
                 ImageUrl = "/images/sections/strategy.jpg",
             },
             new Section
             {
                 Id = 3,
                 Category = SectionType.DirectorWord,
                 ImageUrl = "/images/sections/director.jpg",
             },
             new Section
             {
                 Id = 4,
                 Category = SectionType.PrivacyPolicy,
                 ImageUrl = null,
             },
             new Section
             {
                 Id = 5,
                 Category = SectionType.TermsAndConditions,
                 ImageUrl = null,
             },
             new Section
             {
                 Id = 6,
                 Category = SectionType.QualityPolicy,
                 ImageUrl = null,
             },
                  // ✅ News 1
               new Section
               {
                   Id = 7,
                   Category = SectionType.News,
                   ImageUrl = "/images/news/news1.jpg",
               },
               // ✅ News 2
               new Section
               {
                   Id = 8,
                   Category = SectionType.News,
                   ImageUrl = "/images/news/news2.jpg",
               }
            
             
         );

            // ✅ SectionTranslations Seed
            modelBuilder.Entity<SectionTranslation>().HasData(
                // About Us
                new SectionTranslation
                {
                    Id = 1,
                    SectionId = 1,
                    LanguageCode = "ar",
                    Title = "من نحن",
                    Description = "نادي الفجيرة الفني يهتم بتطوير الإبداع والمواهب الفنية في مختلف المجالات."
                },
                new SectionTranslation
                {
                    Id = 2,
                    SectionId = 1,
                    LanguageCode = "en",
                    Title = "About Us",
                    Description = "Fujairah Art Club focuses on nurturing creativity and artistic talents in various fields."
                },

                // Strategy & Goals
                new SectionTranslation
                {
                    Id = 3,
                    SectionId = 2,
                    LanguageCode = "ar",
                    Title = "الاستراتيجية والأهداف",
                    Description = "نهدف إلى بناء مجتمع فني مبدع يساهم في تنمية الثقافة والإبداع."
                },
                new SectionTranslation
                {
                    Id = 4,
                    SectionId = 2,
                    LanguageCode = "en",
                    Title = "Strategy & Goals",
                    Description = "Our goal is to build a creative art community that promotes culture and innovation."
                },

                // Director Word
                new SectionTranslation
                {
                    Id = 5,
                    SectionId = 3,
                    LanguageCode = "ar",
                    Title = "كلمة المدير",
                    Description = "يسعدنا دعم المبدعين والمواهب في جميع مجالات الفنون والإبداع."
                },
                new SectionTranslation
                {
                    Id = 6,
                    SectionId = 3,
                    LanguageCode = "en",
                    Title = "Director's Word",
                    Description = "We are delighted to support artists and talents in all areas of art and creativity."
                },

                // Privacy Policy
                new SectionTranslation
                {
                    Id = 7,
                    SectionId = 4,
                    LanguageCode = "ar",
                    Title = "سياسة الخصوصية",
                    Description = "نلتزم بحماية خصوصية المستخدمين وعدم مشاركة بياناتهم إلا وفق القوانين."
                },
                new SectionTranslation
                {
                    Id = 8,
                    SectionId = 4,
                    LanguageCode = "en",
                    Title = "Privacy Policy",
                    Description = "We are committed to protecting user privacy and data in accordance with applicable laws."
                },

                // Terms & Conditions
                new SectionTranslation
                {
                    Id = 9,
                    SectionId = 5,
                    LanguageCode = "ar",
                    Title = "الشروط والأحكام",
                    Description = "باستخدامك لموقعنا، فإنك توافق على شروط الاستخدام المعلنة."
                },
                new SectionTranslation
                {
                    Id = 10,
                    SectionId = 5,
                    LanguageCode = "en",
                    Title = "Terms and Conditions",
                    Description = "By using our website, you agree to the stated terms of use."
                },

                // Quality Policy
                new SectionTranslation
                {
                    Id = 11,
                    SectionId = 6,
                    LanguageCode = "ar",
                    Title = "سياسة الجودة",
                    Description = "نلتزم بتقديم خدمات عالية الجودة وتعزيز ثقافة التميز الفني."
                },
                new SectionTranslation
                {
                    Id = 12,
                    SectionId = 6,
                    LanguageCode = "en",
                    Title = "Quality Policy",
                    Description = "We are committed to delivering high-quality services and promoting artistic excellence."
                }
                ,
                 // ✅ News 1
                new SectionTranslation
                {
                    Id = 13,
                    SectionId = 7,
                    LanguageCode = "ar",
                    Title = "افتتاح معرض الفنون التشكيلية",
                    Description =
        @"أقيم اليوم معرض الفنون التشكيلية في نادي الفجيرة الفني.
شارك في المعرض عدد من الفنانين  ل   شباب   .
تضمن المعرض أعمالًا فنية متنوعة من الرسم والنحت والخ  ال عربي .
حضر الافتتاح عدد من الشخصيات الفنية والثقافية ا ب   ارزة   .
تم تكريم مجموعة من الفنانين الم م   يزين   .
أشاد الحضور بمستوى الإبداع والتنظيم الم تميز .
يستمر المعرض لمدة أسبوع     كامل    .
ندعو جميع المهتمين بالفنون لزيارة المعرض والاستمتاع بالأعما  ال فنية ."
                },
                new SectionTranslation
                {
                    Id = 14,
                    SectionId = 7,
                    LanguageCode = "en",
                    Title = "Opening of the Fine Arts Exhibition",
                    Description =
        @"The Fine Arts Exhibition was inaugurated today at Fujairah Art Club.
        Several young artists participated in the event.
        The exhibition featured various artworks including painting, sculpture, and Arabic calligraphy.
        Many prominent cultural and artistic figures attended.
        Outstanding artists were honored during the ceremony.
        The audience praised the creativity and excellent organization.
        The exhibition will continue for an entire week.
        We invite all art lovers to visit and enjoy the artworks."
                },
        
                // ✅ News 2
                new SectionTranslation
                {
                    Id = 15,
                    SectionId = 8,
                    LanguageCode = "ar",
                    Title = "ورشة فنية للأطفال في نادي الفجيرة",
                    Description =
        @"نظم نادي الفجيرة الفني ورشة فنية مميزة للأطفال.
تعلم المشاركون أساسيات الرسم وا ت   لوين   .
تضمنت الورشة أنشطة تفاعلية محفزة لل     بداع    .
أشرف على الورشة نخبة من المدربين ال تخ  صصين  .
شارك الأطفال في رسم لوحات جماعي  ر  ائعة  .
تم عرض أعمالهم في نهاية الورشة أمام أولياء      لأمور   .
هدفت الورشة إلى تعزيز الثقة بالنفس وتنمية المواهب ا     فنية    .
لاقى النشاط استحسانًا كبيرًا من الحضو لأ   هالي   ."
                },
                new SectionTranslation
                {
                    Id = 16,
                    SectionId = 8,
                    LanguageCode = "en",
                    Title = "Children’s Art Workshop at Fujairah Club",
                    Description =
        @"Fujairah Art Club organized a special art workshop for children.
        Participants learned the basics of drawing and coloring.
        The workshop included interactive and creative activities.
        It was supervised by a group of professional trainers.
        Children participated in creating amazing group paintings.
        Their artworks were showcased to parents at the end.
        The workshop aimed to boost confidence and artistic talent.
        The event received great appreciation from attendees and parents."
                }
               
            );
        
        // تكوين Section
        modelBuilder.Entity<Section>()
                .HasMany(s => s.Translations)
                .WithOne(t => t.Section)
                .HasForeignKey(t => t.SectionId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Section>()
                .HasIndex(s => s.Category);


            // تحويل الـ Enums إلى نصوص في قاعدة البيانات
            modelBuilder.Entity<Section>()
                .Property(s => s.Category)
                .HasConversion<string>();

            // تكوين Event
            modelBuilder.Entity<Event>()
                .HasMany(e => e.Translations)
                .WithOne(t => t.Event)
                .HasForeignKey(t => t.EventId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Event>()
                .HasIndex(e => e.EventType);

            modelBuilder.Entity<Event>()
        .Property(e => e.EventType)
        .HasConversion<string>();

   
            //// علاقة MediaAlbum -> Event (اختيارية)
            //modelBuilder.Entity<MediaAlbum>()
            //    .HasOne(ma => ma.Event)
            //    .WithMany(e => e.MediaAlbums)
            //    .HasForeignKey(ma => ma.EventId)
            //    .OnDelete(DeleteBehavior.Cascade);

            //// علاقة MediaAlbum -> Course (اختيارية)
            //modelBuilder.Entity<MediaAlbum>()
            //    .HasOne(ma => ma.Course)
            //    .WithMany(c => c.MediaAlbums)
            //    .HasForeignKey(ma => ma.CourseId)
            //    .OnDelete(DeleteBehavior.Cascade);



            //   modelBuilder.Entity<Event>()
            //.HasMany(e => e.Albums)
            //.WithOne()
            //.HasForeignKey(a => a.EntityId)
            //.HasPrincipalKey(e => e.Id)
            //.OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Album>()
          .HasMany(a => a.Translations)
          .WithOne(t => t.Album)
          .HasForeignKey(t => t.AlbumId)
          .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Album>()
                .HasMany(a => a.MediaItems)
                .WithOne(m => m.Album)
                .HasForeignKey(m => m.AlbumId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Album>()
                .HasIndex(a => new { a.EntityType, a.EntityId, a.IsActive });

            modelBuilder.Entity<Album>()
                .HasIndex(a => a.DisplayOrder);

            modelBuilder.Entity<Section>()
                .HasMany(s => s.Albums)
                .WithOne()
                .HasForeignKey(a => a.EntityId)
                .HasPrincipalKey(s => s.Id)
                .OnDelete(DeleteBehavior.Cascade);

            // تكوين MediaItem
            modelBuilder.Entity<MediaItem>()
                .HasIndex(m => new { m.AlbumId, m.DisplayOrder });

            modelBuilder.Entity<MediaItem>()
                .HasIndex(m => m.Type);

            // تحويل الـ Enums إلى نصوص
            modelBuilder.Entity<Album>()
                .Property(a => a.EntityType)
                .HasConversion<string>();

            modelBuilder.Entity<MediaItem>()
                .Property(m => m.Type)
                .HasConversion<string>();



            // تكوين UserActivity
          

            //modelBuilder.Entity<UserActivity>()
            //    .HasIndex(ua => new { ua.UserId, ua.CreatedAt });

            //modelBuilder.Entity<UserActivity>()
            //    .HasIndex(ua => new { ua.Type, ua.EntityId });

            // إعدادات Identity الإضافية
            modelBuilder.Entity<Admin>(entity =>
            {
                entity.HasIndex(u => u.Email).IsUnique();
                entity.HasIndex(u => u.IsActive);
            });

            modelBuilder.Entity<MediaAlbum>()
    .HasOne(a => a.Event)
    .WithMany(e => e.MediaAlbums)
    .HasForeignKey(a => a.EventId)
    .OnDelete(DeleteBehavior.Cascade);

   


        }
    }
}
