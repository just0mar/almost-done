using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using SportsPlatform.Auth.Core.DTOs.Request;
using SportsPlatform.Auth.Core.DTOs.Response;
using SportsPlatform.Auth.Core.Enums;
using SportsPlatform.Auth.Core.Interfaces;
using SportsPlatform.Auth.Infrastructure.Data;

namespace SportsPlatform.Auth.Api.Controllers;

[ApiController]
[Route("users")]
[Authorize]
public class UserController : ControllerBase
{
    private readonly AppDbContext _db;
    private readonly IFileStorageService _fileStorage;
    private readonly ITokenService _tokenService;

    public UserController(AppDbContext db, IFileStorageService fileStorage, ITokenService tokenService)
    {
        _db = db;
        _fileStorage = fileStorage;
        _tokenService = tokenService;
    }

    [HttpPut("me")]
    public async Task<IActionResult> UpdateProfile([FromBody] UpdateProfileRequest request)
    {
        var userId = GetCallerUserId();
        if (userId == null) return Unauthorized(new { error = "Invalid token." });

        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId.Value);
        if (user == null) return NotFound(new { error = "User not found." });

        if (request.Name != null) user.Name = request.Name;
        if (request.Username != null) user.Username = request.Username;
        if (request.Bio != null) user.Bio = request.Bio;
        if (request.Dob.HasValue) user.Dob = request.Dob;
        if (request.PhoneNumber != null) user.PhoneNumber = request.PhoneNumber;
        if (request.YearsOfExperience.HasValue) user.YearsOfExperience = request.YearsOfExperience;
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        return Ok(new UserInfoDto
        {
            UserId = user.UserId,
            Email = user.Email,
            Name = user.Name,
            Username = user.Username,
            PhoneNumber = user.PhoneNumber,
            Dob = user.Dob,
            Bio = user.Bio,
            YearsOfExperience = user.YearsOfExperience,
            ProfileImageUrl = user.ProfileImageUrl,
            IsAdmin = user.IsAdmin,
        });
    }

    [HttpPost("me/profile-image")]
    public async Task<IActionResult> UploadProfileImage([FromForm] IFormFile? image)
    {
        var userId = GetCallerUserId();
        if (userId == null) return Unauthorized(new { error = "Invalid token." });
        if (image == null || image.Length == 0)
            return BadRequest(new { error = "Profile image is required." });

        var user = await _db.Users.FirstOrDefaultAsync(u => u.UserId == userId.Value)
            ?? throw new InvalidOperationException("User not found.");

        var oldImage = user.ProfileImageUrl;
        user.ProfileImageUrl = await _fileStorage.SaveFileAsync(
            image.OpenReadStream(),
            image.FileName,
            "users");
        user.UpdatedAt = DateTime.UtcNow;

        await _db.SaveChangesAsync();

        if (!string.IsNullOrWhiteSpace(oldImage))
            await _fileStorage.DeleteFileAsync(oldImage);

        return Ok(new { profileImageUrl = user.ProfileImageUrl });
    }

    [HttpDelete("me")]
    public async Task<IActionResult> DeleteMyAccount()
    {
        var userId = GetCallerUserId();
        if (userId == null) return Unauthorized(new { error = "Invalid token." });

        var ownsActiveClub = await _db.Clubs
            .IgnoreQueryFilters()
            .AnyAsync(c => c.CreatedBy == userId.Value && c.DeletedAt == null);

        if (ownsActiveClub)
            return BadRequest(new { error = "Delete or transfer your club before deleting your account." });

        var user = await _db.Users
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(u => u.UserId == userId.Value && u.DeletedAt == null);

        if (user == null) return NotFound(new { error = "User not found." });

        await _tokenService.RevokeAllUserTokensAsync(user.UserId);

        var now = DateTime.UtcNow;
        var activeClubMemberships = await _db.ClubMemberships
            .IgnoreQueryFilters()
            .Where(cm => cm.UserId == user.UserId && cm.Status == MembershipStatus.Active)
            .ToListAsync();

        foreach (var membership in activeClubMemberships)
        {
            membership.Status = MembershipStatus.Left;
            membership.UpdatedAt = now;
        }

        var activeTeamMemberships = await _db.TeamMemberships
            .IgnoreQueryFilters()
            .Where(tm => tm.UserId == user.UserId && tm.Status == MembershipStatus.Active)
            .ToListAsync();

        foreach (var membership in activeTeamMemberships)
        {
            membership.Status = MembershipStatus.Left;
            membership.UpdatedAt = now;
        }

        var playerProfile = await _db.PlayerProfiles
            .IgnoreQueryFilters()
            .FirstOrDefaultAsync(pp => pp.UserId == user.UserId);

        if (playerProfile != null)
        {
            playerProfile.DeletedAt = now;
            playerProfile.UpdatedAt = now;

            var currentPlayerTeams = await _db.PlayerTeams
                .IgnoreQueryFilters()
                .Where(pt => pt.PlayerId == playerProfile.PlayerId && pt.IsCurrent)
                .ToListAsync();

            foreach (var playerTeam in currentPlayerTeams)
            {
                playerTeam.IsCurrent = false;
                playerTeam.LeftDate = DateOnly.FromDateTime(now);
                playerTeam.UpdatedAt = now;
            }
        }

        user.Email = $"deleted-{user.UserId:N}@deleted.local";
        user.Username = null;
        user.Name = "Deleted user";
        user.PhoneNumber = null;
        user.Dob = null;
        user.Bio = null;
        user.YearsOfExperience = null;
        user.ProfileImageUrl = null;
        user.IsAdmin = false;
        user.DeletedAt = now;
        user.UpdatedAt = now;

        await _db.SaveChangesAsync();
        return Ok(new { message = "Account deleted successfully." });
    }

    private Guid? GetCallerUserId()
    {
        var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
        return Guid.TryParse(userIdClaim, out var userId) ? userId : null;
    }
}

