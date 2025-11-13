using FClub.Application.Common;
using FClub.Domain.DTOS.ContactUsForm;
using FClub.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Contracts.Interfaces
{
    public interface IContactFormService
    {
        Task<PagedResult<ContactListResponse>> GetAllContactsAsync(int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default);

        Task<RequestResponse<ContactListResponse>> GetContactByIdAsync(
        int id,
        CancellationToken cancellationToken = default);
        Task<RequestResponse<bool>> ContactExistsAsync(
int id,
CancellationToken cancellationToken = default);
        Task<bool> CreateContactAsync(
       CreateContactRequest request,
       CancellationToken cancellationToken = default);
    }
}
