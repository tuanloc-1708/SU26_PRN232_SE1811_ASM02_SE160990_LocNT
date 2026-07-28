using StudyHub.Entities.LocNT.Models;
using StudyHub.Repositories.LocNT;
using StudyHub.Services.LocNT.DTOs.Announcement;
using StudyHub.Services.LocNT.DTOs.Common;
using Mapster;

namespace StudyHub.Services.LocNT;

public class AnnouncementLocNtService(IAnnouncementLocNtRepository announcementRepo) : IAnnouncementLocNtService
{
    private readonly IAnnouncementLocNtRepository _announcementRepo = announcementRepo;

    public async Task<List<AnnouncementLocNt>> GetAllAsync()
    {
        try
        {
            return await _announcementRepo.GetAllAsync();
        }
        catch
        {
            throw;
        }
    }

    public async Task<AnnouncementGetByIdResponse?> GetByIdAsync(Guid id)
    {
        try
        {
            var item = await _announcementRepo.GetByIdAsync(id)
                ?? throw new InvalidDataException("Announcement is not found");

            return item.Adapt<AnnouncementGetByIdResponse>();
        }
        catch
        {
            throw;
        }
    }

    public async Task<PagedResult<AnnouncementLocNt>> SearchAsync(AnnouncementSearchRequest request)
    {
        try
        {
            var (items, totalItems) = await _announcementRepo.SearchAsync(
                request.Title,
                request.IsActive,
                request.CreatedBy,
                1,
                10);

            return new PagedResult<AnnouncementLocNt>
            {
                Items = items,
                PageNumber = 1,
                PageSize = 10,
                TotalItems = totalItems
            };
        }
        catch
        {
            throw;
        }
    }

    public async Task<int> CreateAsync(AnnouncementCreateRequest request, string createdByUserId)
    {
        try
        {
            var item = request.Adapt<AnnouncementLocNt>();
            item.IdLocNt = Guid.NewGuid();
            item.CreatedBy = createdByUserId;
            item.CreatedAt = DateTime.UtcNow;
            item.IsDeleted = false;
            return await _announcementRepo.CreateAsync(item);
        }
        catch
        {
            throw;
        }
    }

    public async Task<int> UpdateAsync(Guid id, AnnouncementUpdateRequest request)
    {
        var existing = await _announcementRepo.GetByIdAsync(id);
        if (existing == null)
        {
            return 0;
        }

        var config = new TypeAdapterConfig();
        config.NewConfig<AnnouncementUpdateRequest, AnnouncementLocNt>()
              .IgnoreNullValues(true);

        request.Adapt(existing, config);
        existing.UpdatedAt = DateTime.UtcNow;
        return await _announcementRepo.UpdateAsync(existing);
    }

    public async Task<bool> DeleteAsync(Guid id)
    {
        try
        {
            var existing = await _announcementRepo.GetByIdAsync(id);
            if (existing == null)
            {
                return false;
            }

            // Soft delete
            existing.IsDeleted = true;
            existing.UpdatedAt = DateTime.UtcNow;
            await _announcementRepo.UpdateAsync(existing);
            return true;
        }
        catch
        {
            throw;
        }
    }
}
