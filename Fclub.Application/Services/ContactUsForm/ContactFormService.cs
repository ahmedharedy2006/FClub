using AutoMapper;
using FClub.Application.Common;
using FClub.Application.Contracts.Interfaces;
using FClub.Application.Services.Account;
using FClub.Domain.DTOS.ContactUsForm;
using FClub.Domain.Entities;
using FClub.Infrastructure.Repositories;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Application.Services.ContactUsForm
{
    public class ContactFormService : IContactFormService
    {
        private readonly IRepository<ContactForm,int> _contactRepository;
        private readonly ILogger<ContactFormService> _logger;
        private readonly IAppLocalizer _localizer;
        private readonly IMapper _mapper;

        public ContactFormService(
            IRepository<ContactForm, int> contactRepository,
            ILogger<ContactFormService> logger,
            IAppLocalizer localizer,
            IMapper mapper)
        {
            _contactRepository = contactRepository;
            _logger = logger;
            _localizer = localizer;
            _mapper = mapper;
        }

        //public async Task<RequestResponse<IEnumerable<ContactListResponse>>> GetAllContactsAsync(
        //    CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        cancellationToken.ThrowIfCancellationRequested();

        //        var contacts = await _contactRepository.GetAllAsync();

        //        var response = _mapper.Map<IEnumerable<ContactListResponse>>(contacts);

        //        _logger.LogInformation("Retrieved {Count} contacts successfully", contacts.Count());
        //        return RequestResponse<IEnumerable<ContactListResponse>>.Ok(
        //            data: response,
        //            message: _localizer["ContactsRetrievedSuccessfully"]
        //        );
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        _logger.LogInformation("Get all contacts operation was cancelled");
        //        return RequestResponse<IEnumerable<ContactListResponse>>.Fail("Operation was cancelled");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while retrieving all contacts");
        //        return RequestResponse<IEnumerable<ContactListResponse>>.InternalServerError(_localizer["SystemError"]);
        //    }
        //}

        public async Task<PagedResult<ContactListResponse>> GetAllContactsAsync(
    int pageNumber = 1, int pageSize = 10, CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var query = _contactRepository.Query(); // تأكد أن الريبو يدعم IQueryable
                var totalCount = await query.CountAsync(cancellationToken);

                var contacts = await query
                    .OrderByDescending(c => c.CreatedAt)
                    .Skip((pageNumber - 1) * pageSize)
                    .Take(pageSize)
                    .ToListAsync(cancellationToken);

                var mappedContacts = _mapper.Map<IEnumerable<ContactListResponse>>(contacts);

                _logger.LogInformation("Retrieved {Count} contacts successfully (Page {Page})", mappedContacts.Count(), pageNumber);

                return new PagedResult<ContactListResponse>
                {
                    Items = mappedContacts,
                    TotalCount = totalCount,
                    PageNumber = pageNumber,
                    PageSize = pageSize
                };
            }
            catch (OperationCanceledException)
            {
                _logger.LogWarning("Contacts pagination was cancelled.");
                return new PagedResult<ContactListResponse>();
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving paged contacts.");
                return new PagedResult<ContactListResponse>();
            }
        }

        public async Task<RequestResponse<bool>> ContactExistsAsync(
    int id,
    CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var exists = await _contactRepository.ExistsAsync(e => e.Id == id);

                return RequestResponse<bool>.Ok(
                    data: exists,
                    message: exists ? _localizer["ContactExists"] : _localizer["ContactNotFound"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Contact exists check operation was cancelled for ID: {ContactId}", id);
                return RequestResponse<bool>.Fail("Operation was cancelled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while checking if contact exists with ID: {ContactId}", id);
                return RequestResponse<bool>.InternalServerError(_localizer["SystemError"]);
            }
        }
     
        public async Task<RequestResponse<ContactListResponse>> GetContactByIdAsync(
            int id,
            CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                var contact = await _contactRepository.GetByIdAsync(id);
                if (contact == null)
                {
                    _logger.LogWarning("Contact with ID {ContactId} not found", id);
                    return RequestResponse<ContactListResponse>.NotFound(_localizer["ContactNotFound"]);
                }

                var response = _mapper.Map<ContactListResponse>(contact);

                _logger.LogInformation("Retrieved contact with ID {ContactId} successfully", id);
                return RequestResponse<ContactListResponse>.Ok(
                    data: response,
                    message: _localizer["ContactRetrievedSuccessfully"]
                );
            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Get contact by ID operation was cancelled for ID: {ContactId}", id);
                return RequestResponse<ContactListResponse>.Fail("Operation was cancelled");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while retrieving contact with ID: {ContactId}", id);
                return RequestResponse<ContactListResponse>.InternalServerError(_localizer["SystemError"]);
            }
        }

        public async Task<bool> CreateContactAsync(
       CreateContactRequest request,
       CancellationToken cancellationToken = default)
        {
            try
            {
                cancellationToken.ThrowIfCancellationRequested();

                // التحقق من وجود اتصال بنفس البريد الإلكتروني أو الهاتف
                var existingContact = await _contactRepository.FindAsync(c => c.Massage == request.Message);

                if (existingContact.Count() != 0)
                {
                    return false;
                }

                var contact = _mapper.Map<ContactForm>(request);
                contact.CreatedAt = DateTime.UtcNow;

               await _contactRepository.AddAsync(contact);
              var result=  await _contactRepository.SaveAsync(cancellationToken);

                return (result > 0);

            }
            catch (OperationCanceledException)
            {
                _logger.LogInformation("Create contact operation was cancelled");
                return false;
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while creating contact");
                return false;

            }
        }

        //public async Task<RequestResponse<ContactFormResponse>> UpdateContactAsync(
        //    int id,
        //    UpdateContactRequest request,
        //    CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        cancellationToken.ThrowIfCancellationRequested();

        //        var existingContact = await _contactRepository.GetByIdAsync(id);
        //        if (existingContact == null)
        //        {
        //            return RequestResponse<ContactFormResponse>.NotFound(_localizer["ContactNotFound"]);
        //        }

        //        _mapper.Map(request, existingContact);
        //        existingContact.UpdatedAt = DateTime.UtcNow;
        //        existingContact.UpdatedBy = _currentUserService.UserId;

        //        await _contactRepository.UpdateAsync(existingContact);
        //        await _contactRepository.SaveAsync(cancellationToken);

        //        var response = _mapper.Map<ContactFormResponse>(existingContact);

        //        _logger.LogInformation("Updated contact with ID {ContactId}", id);
        //        return RequestResponse<ContactFormResponse>.Ok(
        //            data: response,
        //            message: _localizer["ContactUpdatedSuccessfully"]
        //        );
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        _logger.LogInformation("Update contact operation was cancelled for ID: {ContactId}", id);
        //        return RequestResponse<ContactFormResponse>.Fail("Operation was cancelled");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while updating contact with ID: {ContactId}", id);
        //        return RequestResponse<ContactFormResponse>.InternalServerError(_localizer["SystemError"]);
        //    }
        //}

        //public async Task<RequestResponse> DeleteContactAsync(
        //    int id,
        //    CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        cancellationToken.ThrowIfCancellationRequested();

        //        if (!await _contactRepository.ExistsAsync(id))
        //        {
        //            return RequestResponse.NotFound(_localizer["ContactNotFound"]);
        //        }

        //        await _contactRepository.Remove(id);
        //        await _contactRepository.S(cancellationToken);

        //        _logger.LogInformation("Deleted contact with ID {ContactId}", id);
        //        return RequestResponse.Ok(message: _localizer["ContactDeletedSuccessfully"]);
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        _logger.LogInformation("Delete contact operation was cancelled for ID: {ContactId}", id);
        //        return RequestResponse.Fail("Operation was cancelled");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while deleting contact with ID: {ContactId}", id);
        //        return RequestResponse.InternalServerError(_localizer["SystemError"]);
        //    }
        //}



        //public async Task<RequestResponse<IEnumerable<ContactListResponse>>> SearchContactsAsync(
        //    string searchTerm,
        //    CancellationToken cancellationToken = default)
        //{
        //    try
        //    {
        //        cancellationToken.ThrowIfCancellationRequested();

        //        if (string.IsNullOrWhiteSpace(searchTerm))
        //        {
        //            return await GetAllContactsAsync(cancellationToken);
        //        }

        //        var contacts = await _contactRepository.FindAllAsync(c =>
        //            c.FirstName.Contains(searchTerm) ||
        //            c.LastName.Contains(searchTerm) ||
        //            c.Email.Contains(searchTerm) ||
        //            c.PhoneNumber.Contains(searchTerm) ||
        //            c.Subject.Contains(searchTerm));

        //        var response = _mapper.Map<IEnumerable<ContactListResponse>>(contacts);

        //        _logger.LogInformation("Searched contacts with term '{SearchTerm}', found {Count} results",
        //            searchTerm, contacts.Count());

        //        return RequestResponse<IEnumerable<ContactListResponse>>.Ok(
        //            data: response,
        //            message: _localizer["ContactsSearchCompleted"]
        //        );
        //    }
        //    catch (OperationCanceledException)
        //    {
        //        _logger.LogInformation("Search contacts operation was cancelled for term: {SearchTerm}", searchTerm);
        //        return RequestResponse<IEnumerable<ContactListResponse>>.Fail("Operation was cancelled");
        //    }
        //    catch (Exception ex)
        //    {
        //        _logger.LogError(ex, "Error while searching contacts with term: {SearchTerm}", searchTerm);
        //        return RequestResponse<IEnumerable<ContactListResponse>>.InternalServerError(_localizer["SystemError"]);
        //    }
        //}
    }
}
