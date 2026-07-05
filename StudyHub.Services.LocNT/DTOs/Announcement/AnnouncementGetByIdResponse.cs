namespace StudyHub.Services.LocNT.DTOs.Announcement;

public class AnnouncementGetByIdResponse
{
    public Guid IdLocNt { get; set; }

    public string Title { get; set; } = string.Empty;

    public string Content { get; set; } = string.Empty;

    public bool IsActive { get; set; }

    public string CreatedBy { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public DateTime? ExpiresAt { get; set; }

    public int Priority { get; set; }

    public string PriorityLabel => Priority switch
    {
        0 => "Normal",
        1 => "Important",
        2 => "Urgent",
        _ => "Unknown"
    };
}
