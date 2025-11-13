using AutoMapper;
using FClub.Domain.Common;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Entities;
using FClub.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public class ContactUsRepository : Repository<ContactUs, int>, IContactUsRepository
    {
        private readonly AppDbContext _context;
        private readonly IMapper _mapper;

        public ContactUsRepository(AppDbContext context, IMapper mapper) : base(context)
        {
            _context = context;
            _mapper = mapper;
        }

        public async Task<RequestResponse<ContactUsDto>> GetContactUsAsync()
        {
            try
            {
                var contactUs = await _context.ContactUs
                    .OrderByDescending(c => c.CreatedAt)
                    .Select(c => new ContactUsDto
                    {
                        Id = c.Id,
                        WebsitNameAr = c.WebsitNameAr,
                        WebsitNameEn = c.WebsitNameEn,
                        Email = c.Email,
                        Phone1 = c.Phone1,
                        Phone2 = c.Phone2,
                        AddressAr = c.AddressAr,
                        AddressEn = c.AddressEn,
                        Keywords = c.Keywords,
                        DescriptionAr = c.DescriptionAr,
                        DescriptionEn= c.DescriptionEn,
                        GoogleMapUrl = c.GoogleMapUrl,
                        FacebookUrl = c.FacebookUrl,
                        TwitterUrl = c.TwitterUrl,
                        InstagramUrl = c.InstagramUrl,
                        YoutubeUrl = c.YoutubeUrl,
                        TikTokUrl = c.TikTokUrl,
                        LinkedInUrl = c.LinkedInUrl,
                        WorkingHours = c.WorkingHours,
                        Extraconnaction = c.Extraconnaction,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        //Sections = c.Sections.Where(s => s.IsActive).Select(s => new SectionDto
                        //{
                        //    Id = s.Id,
                        //    ImageUrl = s.ImageUrl,
                        //    Category = s.Category,
                        //    IsActive = s.IsActive,
                        //    CreatedAt = s.CreatedAt,
                        //    UpdatedAt = s.UpdatedAt,
                        //    Translations = s.Translations.Select(st => new SectionTranslationDto
                        //    {
                        //        LanguageCode = st.LanguageCode,
                        //        Title = st.Title,
                        //        Description = st.Description
                        //    }).ToList()
                        //}).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (contactUs == null)
                    return RequestResponse<ContactUsDto>.NotFound("No contact information found");

                return RequestResponse<ContactUsDto>.Success(contactUs, "Contact information retrieved successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<ContactUsDto>.InternalServerError($"Error retrieving contact information: {ex.Message}");
            }
        }

        public async Task<RequestResponse<ContactUsDto>> GetLocalizedContactUsAsync(string languageCode)
        {
            try
            {
                var contactUs = await _context.ContactUs
                    .OrderByDescending(c => c.CreatedAt)
                    .Select(c => new ContactUsDto
                    {
                        Id = c.Id,
                        WebsitNameAr = c.WebsitNameAr,
                        WebsitNameEn = c.WebsitNameEn,
                        Email = c.Email,
                        Phone1 = c.Phone1,
                        Phone2 = c.Phone2,
                        AddressAr = c.AddressAr,
                        AddressEn = c.AddressEn,
                        Keywords = c.Keywords,
                        DescriptionAr = c.DescriptionAr,
                        DescriptionEn = c.DescriptionEn,
                        GoogleMapUrl = c.GoogleMapUrl,
                        FacebookUrl = c.FacebookUrl,
                        TwitterUrl = c.TwitterUrl,
                        InstagramUrl = c.InstagramUrl,
                        YoutubeUrl = c.YoutubeUrl,
                        TikTokUrl = c.TikTokUrl,
                        LinkedInUrl = c.LinkedInUrl,
                        WorkingHours = c.WorkingHours,
                        Extraconnaction = c.Extraconnaction,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        //Sections = c.Sections.Where(s => s.IsActive).Select(s => new SectionDto
                        //{
                        //    Id = s.Id,
                        //    ImageUrl = s.ImageUrl,
                        //    Category = s.Category,
                        //    IsActive = s.IsActive,
                        //    CreatedAt = s.CreatedAt,
                        //    UpdatedAt = s.UpdatedAt,
                        //    Translations = s.Translations
                        //        .Where(st => st.LanguageCode == languageCode)
                        //        .Select(st => new SectionTranslationDto
                        //        {
                        //            LanguageCode = st.LanguageCode,
                        //            Title = st.Title,
                        //            Description = st.Description
                        //        }).ToList()
                        //}).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (contactUs == null)
                    return RequestResponse<ContactUsDto>.NotFound("No contact information found");

                return RequestResponse<ContactUsDto>.Success(contactUs, $"Localized contact information retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<ContactUsDto>.InternalServerError($"Error retrieving localized contact information: {ex.Message}");
            }
        }

        public async Task<RequestResponse<ContactInfoDto>> GetLocalizedContactInfoAsync(string languageCode)
        {
            try
            {
                var contactInfo = await _context.ContactUs
                    .Select(c => new ContactInfoDto
                    {
                        WebsitNameAr = c.WebsitNameAr,
                        WebsitNameEn = c.WebsitNameEn,
                        Email = c.Email,
                        Phone1 = c.Phone1,
                        Phone2 = c.Phone2,
                        AddressAr = c.AddressAr,
                        AddressEn = c.AddressEn,
                        KeyWords = c.Keywords,
                        DescriptionAr = c.DescriptionAr,
                        DescriptionEn = c.DescriptionEn,
                        GoogleMapUrl = c.GoogleMapUrl,
                        FacebookUrl = c.FacebookUrl,
                        TwitterUrl = c.TwitterUrl,
                        InstagramUrl = c.InstagramUrl,
                        YoutubeUrl = c.YoutubeUrl,
                        TikTokUrl = c.TikTokUrl,
                        LinkedInUrl = c.LinkedInUrl,
                        WorkingHours = c.WorkingHours,
                        Extraconnaction = c.Extraconnaction,
                        //    Sections = c.Sections.Where(s => s.IsActive).Select(s => new SectionDto
                        //    {
                        //        Id = s.Id,
                        //        ImageUrl = s.ImageUrl,
                        //        Category = s.Category,
                        //        IsActive = s.IsActive,
                        //        CreatedAt = s.CreatedAt,
                        //        UpdatedAt = s.UpdatedAt,
                        //        Translations = s.Translations
                        //            .Where(st => st.LanguageCode == languageCode)
                        //            .Select(st => new SectionTranslationDto
                        //            {
                        //                LanguageCode = st.LanguageCode,
                        //                Title = st.Title,
                        //                Description = st.Description
                        //            }).ToList()
                        //}).ToList()
                    })
                    .FirstOrDefaultAsync();

                if (contactInfo == null)
                    return RequestResponse<ContactInfoDto>.NotFound("No contact information found");

                return RequestResponse<ContactInfoDto>.Success(contactInfo, $"Localized contact info retrieved successfully for language {languageCode}");
            }
            catch (Exception ex)
            {
                return RequestResponse<ContactInfoDto>.InternalServerError($"Error retrieving localized contact info: {ex.Message}");
            }
        }

        public async Task<RequestResponse<ContactUsDto>> CreateContactUsAsync(CreateContactUsDto createDto)
        {
            try
            {
                var contactUs = _mapper.Map<ContactUs>(createDto);
                contactUs.CreatedAt = DateTime.UtcNow;

                _context.ContactUs.Add(contactUs);
                await _context.SaveChangesAsync();

                // Explicit Projection بعد الإنشاء
                var result = await _context.ContactUs
                    .Where(c => c.Id == contactUs.Id)
                    .Select(c => new ContactUsDto
                    {
                        Id = c.Id,
                        WebsitNameAr = c.WebsitNameAr,
                        WebsitNameEn = c.WebsitNameEn,
                        Email = c.Email,
                        Phone1 = c.Phone1,
                        Phone2 = c.Phone2,
                        AddressAr = c.AddressAr,
                        AddressEn = c.AddressEn,
                        Keywords = c.Keywords,
                        DescriptionAr = c.DescriptionAr,
                        DescriptionEn = c.DescriptionEn,
                        GoogleMapUrl = c.GoogleMapUrl,
                        FacebookUrl = c.FacebookUrl,
                        TwitterUrl = c.TwitterUrl,
                        InstagramUrl = c.InstagramUrl,
                        YoutubeUrl = c.YoutubeUrl,
                        TikTokUrl = c.TikTokUrl,
                        LinkedInUrl = c.LinkedInUrl,
                        WorkingHours = c.WorkingHours,
                        Extraconnaction = c.Extraconnaction,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        //Sections = c.Sections.Where(s => s.IsActive).Select(s => new SectionDto
                        //{
                        //    Id = s.Id,
                        //    ImageUrl = s.ImageUrl,
                        //    Category = s.Category,
                        //    IsActive = s.IsActive,
                        //    CreatedAt = s.CreatedAt,
                        //    UpdatedAt = s.UpdatedAt,
                        //    Translations = s.Translations.Select(st => new SectionTranslationDto
                        //    {
                        //        LanguageCode = st.LanguageCode,
                        //        Title = st.Title,
                        //        Description = st.Description
                        //    }).ToList()
                        //}).ToList()
                    })
                    .FirstOrDefaultAsync();

                return RequestResponse<ContactUsDto>.Success(result, "Contact information created successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<ContactUsDto>.InternalServerError($"Error creating contact information: {ex.Message}");
            }
        }

        public async Task<RequestResponse<ContactUsDto>> UpdateContactUsAsync(int id, UpdateContactUsDto updateDto)
        {
            try
            {
                var contactUs = await _context.ContactUs
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (contactUs == null)
                    return RequestResponse<ContactUsDto>.NotFound("Contact information not found");

                // تحديث الخصائص الأساسية
                _mapper.Map(updateDto, contactUs);
                contactUs.UpdatedAt = DateTime.UtcNow;

                await _context.SaveChangesAsync();

                // Explicit Projection بعد التحديث
                var result = await _context.ContactUs
                    .Where(c => c.Id == id)
                    .Select(c => new ContactUsDto
                    {
                        Id = c.Id,
                        WebsitNameAr = c.WebsitNameAr,
                        WebsitNameEn = c.WebsitNameEn,
                        Email = c.Email,
                        Phone1 = c.Phone1,
                        Phone2 = c.Phone2,
                        AddressAr = c.AddressAr,
                        AddressEn = c.AddressEn,
                        Keywords = c.Keywords,
                        DescriptionAr = c.DescriptionAr,
                        DescriptionEn = c.DescriptionEn,
                        GoogleMapUrl = c.GoogleMapUrl,
                        FacebookUrl = c.FacebookUrl,
                        TwitterUrl = c.TwitterUrl,
                        InstagramUrl = c.InstagramUrl,
                        YoutubeUrl = c.YoutubeUrl,
                        TikTokUrl = c.TikTokUrl,
                        LinkedInUrl = c.LinkedInUrl,
                        WorkingHours = c.WorkingHours,
                        Extraconnaction = c.Extraconnaction,
                        CreatedAt = c.CreatedAt,
                        UpdatedAt = c.UpdatedAt,
                        //Sections = c.Sections.Where(s => s.IsActive).Select(s => new SectionDto
                        //{
                        //    Id = s.Id,
                        //    ImageUrl = s.ImageUrl,
                        //    Category = s.Category,
                        //    IsActive = s.IsActive,
                        //    CreatedAt = s.CreatedAt,
                        //    UpdatedAt = s.UpdatedAt,
                        //    Translations = s.Translations.Select(st => new SectionTranslationDto
                        //    {
                        //        LanguageCode = st.LanguageCode,
                        //        Title = st.Title,
                        //        Description = st.Description
                        //    }).ToList()
                        //}).ToList()
                    })
                    .FirstOrDefaultAsync();

                return RequestResponse<ContactUsDto>.Success(result, "Contact information updated successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<ContactUsDto>.InternalServerError($"Error updating contact information: {ex.Message}");
            }
        }
        public async Task<RequestResponse<ContactUsDto>> UpdateGoogleMapUrlAsync(int? id, string googleMapUrl)
        {
            var contact = await _context.ContactUs.FirstOrDefaultAsync(c => c.Id == id);
            if (contact == null)
                return RequestResponse<ContactUsDto>.Fail("Contact not found");

            contact.GoogleMapUrl = googleMapUrl;
            contact.UpdatedAt = DateTime.UtcNow;

            await _context.SaveChangesAsync();

            var dto = _mapper.Map<ContactUsDto>(contact);
            return RequestResponse<ContactUsDto>.Success(dto, "Google Map URL updated successfully");
        }

        public async Task<RequestResponse<bool>> DeleteContactUsAsync(int id)
        {
            try
            {
                var contactUs = await _context.ContactUs
                    .FirstOrDefaultAsync(c => c.Id == id);

                if (contactUs == null)
                    return RequestResponse<bool>.NotFound("Contact information not found");

                _context.ContactUs.Remove(contactUs);
                await _context.SaveChangesAsync();

                return RequestResponse<bool>.Success(true, "Contact information deleted successfully");
            }
            catch (Exception ex)
            {
                return RequestResponse<bool>.InternalServerError($"Error deleting contact information: {ex.Message}");
            }
        }
    }
}

