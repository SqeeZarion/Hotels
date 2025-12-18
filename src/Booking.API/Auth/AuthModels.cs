namespace Booking.API.Auth;

public class AuthModels
{
    public record LoginRequest(string Email, string Password);
    public record AuthResponse(string AccessToken);
}