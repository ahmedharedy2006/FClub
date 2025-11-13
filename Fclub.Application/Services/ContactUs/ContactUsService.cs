using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Infrastructure.Repositories;
using Microsoft.Extensions.Localization;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.ContactUs
{
    public class ContactUsService : IContactUsService
    {
        private readonly IContactUsRepository _contactUsRepository;
        private readonly IMapper _mapper;
        private readonly ILogger<ContactUsService> _logger;
        private readonly IAppLocalizer _localizer;

        public ContactUsService(
            IContactUsRepository contactUsRepository,
            IMapper mapper,
            ILogger<ContactUsService> logger,
           IAppLocalizer localizer)
        {
            _contactUsRepository = contactUsRepository;
            _mapper = mapper;
            _logger = logger;
            _localizer = localizer;
        }

        public async Task<ContactUsDto> GetContactUsAsync()
        {
            try
            {
                _logger.LogDebug("Getting contact information");

                var result = await _contactUsRepository.GetContactUsAsync();

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve contact information: {Message}", result.Message);
                    return null;
                }

                _logger.LogInformation("Successfully retrieved contact information");
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact information");
                return null;
            }
        }

        public async Task<ContactUsDto> GetLocalizedContactUsAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized contact information for language: {Language}", currentLang);

                var result = await _contactUsRepository.GetLocalizedContactUsAsync(currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized contact information for language {Language}: {Message}",
                        currentLang, result.Message);
                    return null;
                }

                _logger.LogInformation("Successfully retrieved localized contact information for language {Language}", currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized contact information");
                return null;
            }
        }

        public async Task<ContactInfoDto> GetLocalizedContactInfoAsync()
        {
            try
            {
                var currentLang = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName;
                _logger.LogDebug("Getting localized contact info for language: {Language}", currentLang);

                var result = await _contactUsRepository.GetLocalizedContactInfoAsync(currentLang);

                if (!result.IsSuccess)
                {
                    _logger.LogWarning("Failed to retrieve localized contact info for language {Language}: {Message}",
                        currentLang, result.Message);
                    return null;
                }

                _logger.LogInformation("Successfully retrieved localized contact info for language {Language}", currentLang);
                return result.Data;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving localized contact info");
                return null;
            }
        }

        public async Task<RequestResponse<ContactUsDto>> CreateContactUsAsync(CreateContactUsDto createDto)
        {
            try
            {
                _logger.LogDebug("Creating new contact information");

                // التحقق من صحة المدخلات
                if (createDto == null)
                {
                    _logger.LogWarning("CreateContactUs: Create DTO is null");
                    return RequestResponse<ContactUsDto>.BadRequest(_localizer["ContactDataRequired"]);
                }

                // التحقق من البيانات المطلوبة
                if (string.IsNullOrWhiteSpace(createDto.WebsitNameAr) ||
                    string.IsNullOrWhiteSpace(createDto.WebsitNameEn) ||
                    string.IsNullOrWhiteSpace(createDto.Email) ||
                    string.IsNullOrWhiteSpace(createDto.Phone1) ||
                    string.IsNullOrWhiteSpace(createDto.AddressAr) ||
                    string.IsNullOrWhiteSpace(createDto.AddressEn) ||
                    string.IsNullOrWhiteSpace(createDto.Description))
                {
                    _logger.LogWarning("CreateContactUs: Required fields are missing");
                    return RequestResponse<ContactUsDto>.BadRequest(_localizer["RequiredContactFieldsMissing"]);
                }

                // استدعاء Repository للإنشاء
                var result = await _contactUsRepository.CreateContactUsAsync(createDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("CreateContactUs: Failed to create contact information - {Message}", result.Message);
                    return RequestResponse<ContactUsDto>.Fail(result.Message);
                }

                _logger.LogInformation("CreateContactUs: Successfully created contact information with ID {ContactId}", result.Data?.Id);
                return RequestResponse<ContactUsDto>.Success(
                    result.Data,
                    _localizer["ContactCreatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "CreateContactUs: Unexpected error creating contact information");
                return RequestResponse<ContactUsDto>.InternalServerError(_localizer["UnexpectedContactCreationError"]);
            }
        }

        public async Task<RequestResponse<ContactUsDto>> UpdateContactUsAsync(int id, UpdateContactUsDto updateDto)
        {
            try
            {
                _logger.LogDebug("Updating contact information {ContactUsId}", id);

                // التحقق من صحة المدخلات
                if (id <= 0)
                {
                    _logger.LogWarning("UpdateContactUs: Invalid contact ID {ContactUsId}", id);
                    return RequestResponse<ContactUsDto>.BadRequest(_localizer["InvalidContactId"]);
                }

                if (updateDto == null)
                {
                    _logger.LogWarning("UpdateContactUs: Update DTO is null for contact {ContactUsId}", id);
                    return RequestResponse<ContactUsDto>.BadRequest(_localizer["ContactDataRequired"]);
                }

                // استدعاء Repository للتحديث
                var result = await _contactUsRepository.UpdateContactUsAsync(id, updateDto);

                if (!result.IsSuccess)
                {
                    _logger.LogError("UpdateContactUs: Failed to update contact information {ContactUsId} - {Message}", id, result.Message);
                    return RequestResponse<ContactUsDto>.Fail(result.Message);
                }

                _logger.LogInformation("UpdateContactUs: Successfully updated contact information {ContactUsId}", id);
                return RequestResponse<ContactUsDto>.Success(
                    result.Data,
                    _localizer["ContactUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "UpdateContactUs: Unexpected error updating contact information {ContactUsId}", id);
                return RequestResponse<ContactUsDto>.InternalServerError(_localizer["UnexpectedContactUpdateError"]);
            }
        }
        public async Task<RequestResponse<ContactUsDto>> UpdateGoogleMapUrlAsync(int? id, UpdateGoogleMapUrlDto dto)
        {
            try
            {
                _logger.LogDebug("Updating Google Map URL for contact {ContactUsId}", id);

                if (id <= 0)
                {
                    _logger.LogWarning("Invalid contact ID {ContactUsId}", id);
                    return RequestResponse<ContactUsDto>.BadRequest(_localizer["InvalidContactId"]);
                }

                if (dto == null || string.IsNullOrWhiteSpace(dto.GoogleMapUrl))
                {
                    _logger.LogWarning("Google Map URL is required for contact {ContactUsId}", id);
                    return RequestResponse<ContactUsDto>.BadRequest(_localizer["GoogleMapUrlRequired"]);
                }

                // استدعاء Repository لتحديث الحقل فقط
                var result = await _contactUsRepository.UpdateGoogleMapUrlAsync(id, dto.GoogleMapUrl);

                if (!result.IsSuccess)
                {
                    _logger.LogError("Failed to update Google Map URL for contact {ContactUsId} - {Message}", id, result.Message);
                    return RequestResponse<ContactUsDto>.Fail(result.Message);
                }

                _logger.LogInformation("Successfully updated Google Map URL for contact {ContactUsId}", id);
                return RequestResponse<ContactUsDto>.Success(result.Data, _localizer["GoogleMapUrlUpdatedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while updating Google Map URL for contact {ContactUsId}", id);
                return RequestResponse<ContactUsDto>.InternalServerError(_localizer["UnexpectedErrorUpdatingGoogleMapUrl"]);
            }
        }

        public async Task<RequestResponse<bool>> DeleteContactUsAsync(int id)
        {
            try
            {
                _logger.LogDebug("Deleting contact information {ContactUsId}", id);

                // التحقق من صحة المدخلات
                if (id <= 0)
                {
                    _logger.LogWarning("DeleteContactUs: Invalid contact ID {ContactUsId}", id);
                    return RequestResponse<bool>.BadRequest(_localizer["InvalidContactId"]);
                }

                // استدعاء Repository للحذف
                var result = await _contactUsRepository.DeleteContactUsAsync(id);

                if (!result.IsSuccess)
                {
                    _logger.LogError("DeleteContactUs: Failed to delete contact information {ContactUsId} - {Message}", id, result.Message);
                    return RequestResponse<bool>.Fail(result.Message);
                }

                _logger.LogInformation("DeleteContactUs: Successfully deleted contact information {ContactUsId}", id);
                return RequestResponse<bool>.Success(
                    true,
                    _localizer["ContactDeletedSuccessfully"]);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "DeleteContactUs: Unexpected error deleting contact information {ContactUsId}", id);
                return RequestResponse<bool>.InternalServerError(_localizer["UnexpectedContactDeletionError"]);
            }
        }

        // طرق إضافية مفيدة
        public async Task<RequestResponse<ContactSummaryDto>> GetContactSummaryAsync()
        {
            try
            {
                _logger.LogDebug("Getting contact summary");

                var result = await _contactUsRepository.GetContactUsAsync();

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("Failed to retrieve contact summary: {Message}", result.Message);
                    return RequestResponse<ContactSummaryDto>.NotFound(_localizer["ContactInformationNotFound"]);
                }

                var contactUs = result.Data;
                var summary = new ContactSummaryDto
                {
                    WebsitNameAr = contactUs.WebsitNameAr,
                    WebsitNameEn = contactUs.WebsitNameEn,
                    Email = contactUs.Email,
                    Phone1 = contactUs.Phone1,
                    Phone2 = contactUs.Phone2,
                    AddressAr = contactUs.AddressAr,
                    AddressEn = contactUs.AddressEn,
                    WorkingHours = contactUs.WorkingHours
                };

                _logger.LogInformation("Successfully retrieved contact summary");
                return RequestResponse<ContactSummaryDto>.Success(summary, "Contact summary retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact summary");
                return RequestResponse<ContactSummaryDto>.InternalServerError(_localizer["UnexpectedError"]);
            }
        }

        public async Task<RequestResponse<SocialMediaDto>> GetSocialMediaLinksAsync()
        {
            try
            {
                _logger.LogDebug("Getting social media links");

                var result = await _contactUsRepository.GetContactUsAsync();

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("Failed to retrieve social media links: {Message}", result.Message);
                    return RequestResponse<SocialMediaDto>.NotFound(_localizer["ContactInformationNotFound"]);
                }

                var contactUs = result.Data;
                var socialMedia = new SocialMediaDto
                {
                    FacebookUrl = contactUs.FacebookUrl,
                    TwitterUrl = contactUs.TwitterUrl,
                    InstagramUrl = contactUs.InstagramUrl,
                    YoutubeUrl = contactUs.YoutubeUrl,
                    TikTokUrl = contactUs.TikTokUrl,
                    LinkedInUrl = contactUs.LinkedInUrl
                };

                _logger.LogInformation("Successfully retrieved social media links");
                return RequestResponse<SocialMediaDto>.Success(socialMedia, "Social media links retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving social media links");
                return RequestResponse<SocialMediaDto>.InternalServerError(_localizer["UnexpectedError"]);
            }
        }

        public async Task<RequestResponse<IEnumerable<ContactUsListDto>>> GetAllContactUsAsync()
        {
            try
            {
                _logger.LogDebug("Getting all contact information");

                // يمكنك إضافة هذه الوظيفة في الـ Repository إذا كنت تحتاجها
                var result = await _contactUsRepository.GetAllAsync(); // تأكد من وجود هذه الوظيفة في الـ Repository

                if (result == null || !result.Any())
                {
                    _logger.LogWarning("No contact information found");
                    return RequestResponse<IEnumerable<ContactUsListDto>>.NotFound(_localizer["NoContactInformationFound"]);
                }

                var contactList = result.Select(c => new ContactUsListDto
                {
                    Id = c.Id,
                    WebsitNameAr = c.WebsitNameAr,
                    WebsitNameEn = c.WebsitNameEn,
                    Email = c.Email,
                    Phone1 = c.Phone1,
                    DescriptionAr = c.DescriptionAr,
                    DescriptionEn = c.DescriptionAr,

                    CreatedAt = c.CreatedAt,
                    UpdatedAt = c.UpdatedAt
                }).ToList();

                _logger.LogInformation("Successfully retrieved {Count} contact records", contactList.Count);
                return RequestResponse<IEnumerable<ContactUsListDto>>.Success(contactList, "Contact list retrieved successfully");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving contact list");
                return RequestResponse<IEnumerable<ContactUsListDto>>.InternalServerError(_localizer["UnexpectedError"]);
            }
        }
        public async Task<TopBarInfoDto> GetTopBarInfoAsync()
        {
            try
            {
                _logger.LogDebug("Getting top bar information");

                var result = await _contactUsRepository.GetContactUsAsync();

                if (!result.IsSuccess || result.Data == null)
                {
                    _logger.LogWarning("Failed to retrieve top bar information: {Message}", result.Message);
                    return GetDefaultTopBarInfo();
                }

                var contactUs = result.Data;
                var topBarInfo = new TopBarInfoDto
                {
                    Phone = contactUs.Phone1 ?? "+971 9 222 0191",
                    Email = contactUs.Email ?? "info@domainname.com",
                    LanguageText = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "English" : "العربيه",
                    LanguageLink = "#",
                    ShareText = "Share",
                    SocialMedia = new SocialMediaDto
                    {
                        FacebookUrl = contactUs.FacebookUrl,
                        TwitterUrl = contactUs.TwitterUrl,
                        YoutubeUrl = contactUs.YoutubeUrl,
                        InstagramUrl = contactUs.InstagramUrl,
                        TikTokUrl = contactUs.TikTokUrl,
                        LinkedInUrl = contactUs.LinkedInUrl
                    }
                };

                _logger.LogInformation("Successfully retrieved top bar information");
                return topBarInfo;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving top bar information");
                return GetDefaultTopBarInfo();
            }
        }

        private TopBarInfoDto GetDefaultTopBarInfo()
        {
            return new TopBarInfoDto
            {
                Phone = "+971 9 222 0191",
                Email = "info@domainname.com",
                LanguageText = CultureInfo.CurrentUICulture.TwoLetterISOLanguageName == "ar" ? "English" : "العربيه",
                LanguageLink = "#",
                ShareText = "Share",
                SocialMedia = new SocialMediaDto
                {
                    FacebookUrl = "#",
                    TwitterUrl = "#",
                    YoutubeUrl = "#",
                    InstagramUrl = "#"
                }
            };
        }
    }
}