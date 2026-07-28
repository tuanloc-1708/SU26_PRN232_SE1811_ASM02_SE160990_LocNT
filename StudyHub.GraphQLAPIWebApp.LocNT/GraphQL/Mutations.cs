using StudyHub.Entities.LocNT.Models;
using StudyHub.Services.LocNT;
using StudyHub.Services.LocNT.DTOs.Announcement;
using HotChocolate.Authorization;
using HotChocolate;

namespace StudyHub.GraphQLAPIWebApp.LocNT.GraphQL;

public class Mutations
{
    // LOGIN — lấy token
    public async Task<string?> LoginAsync(LoginLocNtRequest request, [Service] IAuthLocNtService authService)
    {
        var token = await authService.LoginAsync(request);
        if (string.IsNullOrEmpty(token))
            throw new GraphQLException("Invalid email or password.");
            
        return token;
    }

    // CREATE — tạo announcement mới (yêu cầu đăng nhập)
    [Authorize(Roles = new[] { "Admin" })]
    public async Task<int> CreateAsync(
        AnnouncementCreateRequest request,
        [Service] IAnnouncementLocNtService announcementService,
        [Service] IHttpContextAccessor httpContextAccessor)
    {
        ValidateRequest(request);

        var userId = httpContextAccessor.HttpContext?.User?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value
            ?? "anonymous";

        return await announcementService.CreateAsync(request, userId);
    }

    // UPDATE — cập nhật announcement theo Guid (yêu cầu đăng nhập)
    [Authorize(Roles = new[] { "Admin" })]
    public async Task<int> UpdateAsync(Guid id, AnnouncementUpdateRequest request, [Service] IAnnouncementLocNtService announcementService)
    {
        ValidateRequest(request);
        return await announcementService.UpdateAsync(id, request);
    }

    // DELETE — xoá mềm announcement theo Guid (yêu cầu đăng nhập)
    [Authorize(Roles = new[] { "Admin" })]
    public async Task<bool> DeleteAsync(Guid id, [Service] IAnnouncementLocNtService announcementService)
        => await announcementService.DeleteAsync(id);

    private void ValidateRequest(object request)
    {
        var context = new System.ComponentModel.DataAnnotations.ValidationContext(request, serviceProvider: null, items: null);
        var validationResults = new List<System.ComponentModel.DataAnnotations.ValidationResult>();
        bool isValid = System.ComponentModel.DataAnnotations.Validator.TryValidateObject(request, context, validationResults, validateAllProperties: true);

        if (!isValid)
        {
            var errors = string.Join("; ", validationResults.Select(r => r.ErrorMessage));
            throw new GraphQLException(ErrorBuilder.New().SetMessage(errors).SetCode("VALIDATION_ERROR").Build());
        }
    }
}
