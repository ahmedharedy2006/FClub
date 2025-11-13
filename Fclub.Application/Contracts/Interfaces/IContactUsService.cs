using FClub.Application.Common;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.DTOS.FrontEnd;
using FClub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IContactUsService
    {
        Task<ContactUsDto> GetContactUsAsync();
        Task<ContactUsDto> GetLocalizedContactUsAsync();
        Task<ContactInfoDto> GetLocalizedContactInfoAsync();

        Task<RequestResponse<ContactUsDto>> CreateContactUsAsync(CreateContactUsDto createDto);
        Task<RequestResponse<ContactUsDto>> UpdateContactUsAsync(int id, UpdateContactUsDto updateDto);
        Task<RequestResponse<bool>> DeleteContactUsAsync(int id);
        Task<RequestResponse<ContactSummaryDto>> GetContactSummaryAsync();
        Task<RequestResponse<SocialMediaDto>> GetSocialMediaLinksAsync();
        Task<RequestResponse<ContactUsDto>> UpdateGoogleMapUrlAsync(int? id, UpdateGoogleMapUrlDto dto);
        //Task<RequestResponse<bool>> ActivateContactUsAsync(int id);
        //Task<RequestResponse<bool>> DeactivateContactUsAsync(int id);
        Task<TopBarInfoDto> GetTopBarInfoAsync();
    }
}
