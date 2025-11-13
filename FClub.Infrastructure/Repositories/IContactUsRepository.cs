using FClub.Domain.Common;
using FClub.Domain.DTOS.ContactUs;
using FClub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public interface IContactUsRepository : IRepository<ContactUs, int>
    {
        Task<RequestResponse<ContactUsDto>> GetContactUsAsync();
        Task<RequestResponse<ContactUsDto>> GetLocalizedContactUsAsync(string languageCode);
        Task<RequestResponse<ContactInfoDto>> GetLocalizedContactInfoAsync(string languageCode);
        Task<RequestResponse<ContactUsDto>> CreateContactUsAsync(CreateContactUsDto createDto);
        Task<RequestResponse<ContactUsDto>> UpdateContactUsAsync(int id, UpdateContactUsDto updateDto);
        Task<RequestResponse<bool>> DeleteContactUsAsync(int id);
        Task<RequestResponse<ContactUsDto>> UpdateGoogleMapUrlAsync(int? id, string googleMapUrl);
        //Task<RequestResponse<bool>> ActivateContactUsAsync(int id);
        //Task<RequestResponse<bool>> DeactivateContactUsAsync(int id);
    }

}
