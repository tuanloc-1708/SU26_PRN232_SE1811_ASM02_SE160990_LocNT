using System.ComponentModel.DataAnnotations;

namespace StudyHub.Services.LocNT.DTOs.Announcement;

public record AnnouncementCreateRequest(
    [Required(ErrorMessage = "Title is required.")]
    [StringLength(300, ErrorMessage = "Title cannot exceed 300 characters.")]
    string Title,

    [Required(ErrorMessage = "Content is required.")]
    string Content,

    bool IsActive = true,

    DateTime? ExpiresAt = null,

    [Range(0, 2, ErrorMessage = "Priority must be 0 (normal), 1 (important), or 2 (urgent).")]
    int Priority = 0
);
