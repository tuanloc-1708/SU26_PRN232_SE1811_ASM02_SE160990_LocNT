using StudyHub.Entities.LocNT.Models;
using StudyHub.Services.LocNT;
using StudyHub.Services.LocNT.DTOs.Announcement;
using StudyHub.Services.LocNT.DTOs.Common;

namespace StudyHub.GraphQLAPIWebApp.LocNT.GraphQL;

public class Queries
{
    private readonly IAnnouncementLocNtService _announcementService;

    public Queries(IAnnouncementLocNtService announcementService)
        => _announcementService = announcementService;

    // GET ALL — trả về toàn bộ announcements
    public async Task<List<AnnouncementLocNt>> GetAllAsync()
        => await _announcementService.GetAllAsync()
            ?? throw new GraphQLException("No announcements found.");

    // GET BY ID — trả về 1 announcement theo Guid
    public async Task<AnnouncementGetByIdResponse> GetByIdAsync(Guid id)
        => await _announcementService.GetByIdAsync(id)
            ?? throw new GraphQLException($"Announcement with id '{id}' not found.");

    // SEARCH — tìm kiếm có phân trang
    public async Task<PagedResult<AnnouncementLocNt>> SearchAsync(AnnouncementSearchRequest request)
        => await _announcementService.SearchAsync(request)
            ?? throw new GraphQLException("Search returned no results.");
}
