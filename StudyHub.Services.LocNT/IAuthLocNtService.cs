using System.ComponentModel.DataAnnotations;

namespace StudyHub.Services.LocNT;

/// <summary>
/// Interface for authentication business logic (Register, Login).
/// Logout is handled at the Controller level (token blacklist is infrastructure concern).
/// Follows Dependency Inversion Principle — controller depends on this abstraction.
/// </summary>
public interface IAuthLocNtService
{
    /// <summary>
    /// Registers a new user.
    /// Returns null on success, or an error message string if username/email already exists.
    /// </summary>
    Task<string?> RegisterAsync(RegisterLocNtRequest request);

    /// <summary>
    /// Validates credentials and returns a signed JWT token string.
    /// Returns null if credentials are invalid or user is inactive.
    /// </summary>
    Task<string?> LoginAsync(LoginLocNtRequest request);
}

// ─── Request records ──────────────────────────────────────────────────────────

public sealed record LoginLocNtRequest(
    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    string Email,

    [Required(ErrorMessage = "Password is required.")]
    string Password
);

public sealed record RegisterLocNtRequest(
    [Required(ErrorMessage = "Username is required.")]
    [StringLength(50, MinimumLength = 3, ErrorMessage = "Username must be between 3 and 50 characters.")]
    string UserName,

    [Required(ErrorMessage = "Password is required.")]
    [StringLength(100, MinimumLength = 6, ErrorMessage = "Password must be between 6 and 100 characters.")]
    string Password,

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Invalid email format.")]
    [StringLength(256, ErrorMessage = "Email cannot exceed 256 characters.")]
    string Email,

    [StringLength(100, ErrorMessage = "Full name cannot exceed 100 characters.")]
    string? FullName
);
