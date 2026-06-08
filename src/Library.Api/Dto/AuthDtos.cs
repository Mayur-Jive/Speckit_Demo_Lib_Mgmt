namespace Library.Api.Dto;

public record RegisterRequest(string UserName, string Password, string Role);
public record LoginRequest(string UserName, string Password);
public record AuthResponse(string Token);