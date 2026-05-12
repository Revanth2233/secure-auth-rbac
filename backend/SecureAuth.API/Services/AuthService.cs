using Microsoft.EntityFrameworkCore;
using SecureAuth.API.Data;
using SecureAuth.API.DTOs;
using SecureAuth.API.Models;
using BCrypt.Net;

namespace SecureAuth.API.Services;

public interface IAuthService
{
    Task<AuthResponse> LoginAsync(LoginRequest request);
    Task<AuthResponse> RegisterAsync(RegisterRequest request);
    Task<AuthResponse> RefreshAsync(string refreshToken);
    Task RevokeAsync(int userId);
}

public class AuthService(
    AuthDbContext db,
    IJwtTokenService jwt,
    ILogger<AuthService> logger) : IAuthService
{
    public async Task<AuthResponse> LoginAsync(LoginRequest request)
    {
        var user = await db.Users
            .Include(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(u => u.Email == request.Email && u.IsActive)
            ?? throw new UnauthorizedAccessException("Invalid credentials.");

        if (!BCrypt.Net.BCrypt.Verify(request.Password, user.PasswordHash))
            throw new UnauthorizedAccessException("Invalid credentials.");

        user.LastLoginAt = DateTime.UtcNow;
        var refreshToken = jwt.GenerateRefreshToken();
        db.RefreshTokens.Add(new RefreshToken
        {
            UserId = user.UserId,
            Token = refreshToken,
            ExpiresAt = DateTime.UtcNow.AddDays(30)
        });
        await db.SaveChangesAsync();

        logger.LogInformation("User {Email} logged in", request.Email);
        return BuildResponse(user, jwt.GenerateAccessToken(user), refreshToken);
    }

    public async Task<AuthResponse> RegisterAsync(RegisterRequest request)
    {
        if (await db.Users.AnyAsync(u => u.Email == request.Email))
            throw new InvalidOperationException("Email already registered.");

        var user = new User
        {
            Email = request.Email,
            FirstName = request.FirstName,
            LastName = request.LastName,
            PasswordHash = BCrypt.Net.BCrypt.HashPassword(request.Password, workFactor: 12),
        };

        // Assign default Reviewer role
        var reviewerRole = await db.Roles.Include(r => r.Permissions).FirstAsync(r => r.Name == "Reviewer");
        user.UserRoles.Add(new UserRole { Role = reviewerRole });

        db.Users.Add(user);
        var refreshToken = jwt.GenerateRefreshToken();
        db.RefreshTokens.Add(new RefreshToken { User = user, Token = refreshToken, ExpiresAt = DateTime.UtcNow.AddDays(30) });
        await db.SaveChangesAsync();

        logger.LogInformation("User {Email} registered", request.Email);
        return BuildResponse(user, jwt.GenerateAccessToken(user), refreshToken);
    }

    public async Task<AuthResponse> RefreshAsync(string refreshToken)
    {
        var token = await db.RefreshTokens
            .Include(t => t.User).ThenInclude(u => u.UserRoles).ThenInclude(ur => ur.Role).ThenInclude(r => r.Permissions)
            .FirstOrDefaultAsync(t => t.Token == refreshToken && !t.IsRevoked && t.ExpiresAt > DateTime.UtcNow)
            ?? throw new UnauthorizedAccessException("Invalid or expired refresh token.");

        token.IsRevoked = true;
        var newRefresh = jwt.GenerateRefreshToken();
        db.RefreshTokens.Add(new RefreshToken { UserId = token.UserId, Token = newRefresh, ExpiresAt = DateTime.UtcNow.AddDays(30) });
        await db.SaveChangesAsync();

        return BuildResponse(token.User, jwt.GenerateAccessToken(token.User), newRefresh);
    }

    public async Task RevokeAsync(int userId)
    {
        var tokens = await db.RefreshTokens.Where(t => t.UserId == userId && !t.IsRevoked).ToListAsync();
        tokens.ForEach(t => t.IsRevoked = true);
        await db.SaveChangesAsync();
    }

    private static AuthResponse BuildResponse(User user, string access, string refresh)
    {
        var roles = user.UserRoles.Select(ur => ur.Role.Name);
        var perms = user.UserRoles.SelectMany(ur => ur.Role.Permissions).Select(p => $"{p.Resource}:{p.Action}").Distinct();
        return new AuthResponse(access, refresh, 3600,
            new UserInfoDto(user.UserId, user.Email, user.FirstName, user.LastName, roles, perms));
    }
}
