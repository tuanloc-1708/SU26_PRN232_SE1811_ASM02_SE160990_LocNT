using StudyHub.Entities.LocNT.Models;
using StudyHub.Services.LocNT.DTOs.Announcement;
using StudyHub.Services.LocNT.DTOs.Common;

namespace StudyHub.Services.LocNT;

public interface IAnnouncementLocNtService
{
    Task<List<AnnouncementLocNt>> GetAllAsync();

    Task<AnnouncementGetByIdResponse?> GetByIdAsync(Guid id);

    Task<PagedResult<AnnouncementLocNt>> SearchAsync(AnnouncementSearchRequest request);

    Task<int> CreateAsync(AnnouncementCreateRequest request, string createdByUserId);

    Task<int> UpdateAsync(Guid id, AnnouncementUpdateRequest request);

    Task<bool> DeleteAsync(Guid id);
}
