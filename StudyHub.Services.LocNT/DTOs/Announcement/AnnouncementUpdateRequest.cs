using System.ComponentModel.DataAnnotations;

namespace StudyHub.Services.LocNT.DTOs.Announcement;

public record AnnouncementUpdateRequest(
    [StringLength(300, ErrorMessage = "Title cannot exceed 300 characters.")]
    string? Title,

    string? Content,

    bool? IsActive,

    DateTime? ExpiresAt,

    [Range(0, 2, ErrorMessage = "Priority must be 0 (normal), 1 (important), or 2 (urgent).")]
    int? Priority
);
