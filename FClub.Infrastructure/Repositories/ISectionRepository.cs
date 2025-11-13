using FClub.Application.Common;
using FClub.Domain.Common;
using FClub.Domain.DTOS.Filter;
using FClub.Domain.DTOS.News;
using FClub.Domain.DTOS.Section;
using FClub.Domain.Entities;
using FClub.Domain.Enums;
using FClub.Infrastructure.Repositories;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace FClub.Infrastructure.Repositories
{
    public interface ISectionRepository : IRepository<Section, int>
    {
        Task<RequestResponse<List<SectionDto>>> GetAllSectionsAsync();
        Task<RequestResponse<SectionDto>> GetSectionByIdAsync(int id);
        Task<RequestResponse<SectionDto>> CreateSectionAsync(CreateSectionDto createDto);
        Task<RequestResponse<SectionDto>> UpdateSectionAsync(int id, UpdateSectionDto updateDto);
        Task<RequestResponse<bool>> DeleteSectionAsync(int id);
        Task<RequestResponse<List<SectionDto>>> GetSectionsByCategoryAsync(SectionType category);
        Task<RequestResponse<SectionDto>> GetSectionByTypeAsync(SectionType sectionType);
        Task<RequestResponse<List<SectionDto>>> GetLocalizedSectionsByCategoryAsync(SectionType category, string languageCode);
        Task<RequestResponse<SectionDto>> GetLocalizedSectionByTypeAsync(SectionType sectionType, string languageCode);
        Task<RequestResponse<SectionDto>> GetLocalizedSectionByIdAsync(int id, string languageCode);
        Task<RequestResponse<List<SectionDto>>> GetLocalizedSectionsAsync(string languageCode);
        Task<RequestResponse<SectionDto>> GetSectionByTypeAdminAsync(SectionType sectionType);
        Task<RequestResponse<List<SectionDto>>> GetSectionsAsync(SectionType sectionType);
        Task<RequestResponse<SectionDto>> CreateNewsSectionAsync(CreateNewsDto createDto);
        Task<RequestResponse<PagedResultN<SectionDto>>> GetSectionsAsync(
              SectionType sectionType,
              string? searchTerm = null,
              int? year = null,
              int pageNumber = 1,
              int pageSize = 12);
        Task<List<int>> GetAvailableNewsYearsAsync();
        Task<RequestResponse<SectionDto?>> GetLocalizedSectionByCategoryAsync(SectionType category, string languageCode);
        Task<RequestResponse<List<SectionDto>>> GetLatestSectionsAsync(SectionType type, string languageCode, int count = 8);
    }
}
