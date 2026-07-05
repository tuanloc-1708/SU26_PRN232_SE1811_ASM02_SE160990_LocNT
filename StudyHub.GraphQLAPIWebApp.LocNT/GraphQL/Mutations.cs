using StudyHub.Entities.LocNT.Models;
using StudyHub.Services.LocNT;
using StudyHub.Services.LocNT.DTOs.Announcement;
using Microsoft.AspNetCore.Authorization;

namespace StudyHub.GraphQLAPIWebApp.LocNT.GraphQL;

public class Mutations
{
    private readonly IAnnouncementLocNtService _announcementService;

    public Mutations(IAnnouncementLocNtService announcementService)
        => _announcementService = announcementService;

    // CREATE — tạo announcement mới (yêu cầu đăng nhập)
    [Authorize]
    public async Task<int> CreateAsync(
        AnnouncementCreateRequest request,
        [Service] IHttpContextAccessor httpContextAccessor)
    {
        var userId = httpContextAccessor.HttpContext?.User?.FindFirst("sub")?.Value
            ?? httpContextAccessor.HttpContext?.User?.Identity?.Name
            ?? "anonymous";

        return await _announcementService.CreateAsync(request, userId);
    }

    // UPDATE — cập nhật announcement theo Guid (yêu cầu đăng nhập)
    [Authorize]
    public async Task<int> UpdateAsync(Guid id, AnnouncementUpdateRequest request)
        => await _announcementService.UpdateAsync(id, request);

    // DELETE — xoá mềm announcement theo Guid (yêu cầu đăng nhập)
    [Authorize]
    public async Task<bool> DeleteAsync(Guid id)
        => await _announcementService.DeleteAsync(id);
}
