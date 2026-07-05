using StudyHub.Services.LocNT;

namespace StudyHub.GraphQLAPIWebApp.LocNT.Auth;

/// <summary>
/// GraphQL Mutations cho Authentication — Login và Register.
/// Trả về JWT token string khi login thành công.
/// </summary>
public class AuthMutation
{
    private readonly IAuthLocNtService _authService;

    public AuthMutation(IAuthLocNtService authService)
        => _authService = authService;

    // LOGIN — trả về JWT token string, dùng để gọi các mutation có [Authorize]
    public async Task<string> LoginAsync(LoginLocNtRequest request)
    {
        var token = await _authService.LoginAsync(request);

        if (token is null)
            throw new GraphQLException("Invalid credentials or inactive account.");

        return token;
    }

    // REGISTER — đăng ký tài khoản mới
    public async Task<string> RegisterAsync(RegisterLocNtRequest request)
    {
        var error = await _authService.RegisterAsync(request);

        if (error is not null)
            throw new GraphQLException(error);

        return "Registration successful. Please login to get your token.";
    }
}
