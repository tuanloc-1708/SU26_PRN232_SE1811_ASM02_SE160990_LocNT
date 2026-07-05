using System.ComponentModel.DataAnnotations;

namespace StudyHub.Services.LocNT.DTOs.Announcement;

public class AnnouncementSearchRequest
{
    [StringLength(300, ErrorMessage = "Title cannot exceed 300 characters.")]
    public string? Title { get; set; }

    public bool? IsActive { get; set; }

    public string? CreatedBy { get; set; }
}
