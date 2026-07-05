using StudyHub.Entities.LocNT.Models;

namespace StudyHub.Repositories.LocNT;

public interface IAnnouncementLocNtRepository
{
    Task<List<AnnouncementLocNt>> GetAllAsync();
    
    Task<AnnouncementLocNt?> GetByIdAsync(Guid id);
    
    Task<(List<AnnouncementLocNt> Items, int TotalItems)> SearchAsync(
        string? title,
        bool? isActive,
        string? createdBy,
        int pageNumber,
        int pageSize);

    Task<int> CreateAsync(AnnouncementLocNt entity);
    
    Task<int> UpdateAsync(AnnouncementLocNt entity);
}
