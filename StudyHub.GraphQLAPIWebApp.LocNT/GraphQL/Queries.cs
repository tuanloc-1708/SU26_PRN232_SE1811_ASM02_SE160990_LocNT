using StudyHub.Entities.LocNT.Models;
using StudyHub.Services.LocNT;
using StudyHub.Services.LocNT.DTOs.Announcement;
using StudyHub.Services.LocNT.DTOs.Common;

using HotChocolate;
using HotChocolate.Authorization;

namespace StudyHub.GraphQLAPIWebApp.LocNT.GraphQL;

[Authorize]
public class Queries
{
    // GET ALL — trả về toàn bộ announcements
    public async Task<List<AnnouncementLocNt>> GetAllAsync([Service] IAnnouncementLocNtService announcementService)
        => await announcementService.GetAllAsync()
            ?? throw new GraphQLException("No announcements found.");

    // GET BY ID — trả về 1 announcement theo Guid
    public async Task<AnnouncementGetByIdResponse> GetByIdAsync(Guid id, [Service] IAnnouncementLocNtService announcementService)
        => await announcementService.GetByIdAsync(id)
            ?? throw new GraphQLException($"Announcement with id '{id}' not found.");

    // SEARCH — tìm kiếm có phân trang
    public async Task<PagedResult<AnnouncementLocNt>> SearchAsync(AnnouncementSearchRequest request, [Service] IAnnouncementLocNtService announcementService)
        => await announcementService.SearchAsync(request)
            ?? throw new GraphQLException("Search returned no results.");
}
