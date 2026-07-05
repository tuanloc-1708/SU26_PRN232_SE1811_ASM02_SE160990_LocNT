using StudyHub.Entities.LocNT.Models;
using StudyHub.Repositories.LocNT.Base;
using StudyHub.Repositories.LocNT.DBContext;
using Microsoft.EntityFrameworkCore;

namespace StudyHub.Repositories.LocNT;

public class AnnouncementLocNtRepository : GenericRepository<AnnouncementLocNt>, IAnnouncementLocNtRepository
{
    public AnnouncementLocNtRepository()
    {
    }

    public AnnouncementLocNtRepository(StudyHubContext context) => _context = context;

    public new async Task<List<AnnouncementLocNt>> GetAllAsync()
    {
        return await _context.AnnouncementsLocNt
            .Where(x => !x.IsDeleted)
            .OrderByDescending(x => x.CreatedAt)
            .ToListAsync();
    }

    public new async Task<AnnouncementLocNt?> GetByIdAsync(Guid id)
    {
        return await _context.AnnouncementsLocNt
            .FirstOrDefaultAsync(x => x.IdLocNt == id && !x.IsDeleted);
    }

    public async Task<(List<AnnouncementLocNt> Items, int TotalItems)> SearchAsync(
        string? title,
        bool? isActive,
        string? createdBy,
        int pageNumber,
        int pageSize)
    {
        var query = _context.AnnouncementsLocNt
            .Where(x =>
                !x.IsDeleted &&
                (string.IsNullOrEmpty(title) || x.Title.Contains(title)) &&
                (isActive == null || isActive == x.IsActive) &&
                (string.IsNullOrEmpty(createdBy) || x.CreatedBy == createdBy)
            );

        var totalItems = await query.CountAsync();

        var items = await query
            .OrderByDescending(x => x.Priority)
            .ThenByDescending(x => x.CreatedAt)
            .Skip((pageNumber - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        return (items, totalItems);
    }
}
