namespace TaskManagement.Api.DTOs.Auth;

public record AuthResponse(int UserId, string FullName, string Email, string Role, string Token);
