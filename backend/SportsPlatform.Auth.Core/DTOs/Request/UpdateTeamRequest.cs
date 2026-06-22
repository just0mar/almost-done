using System.ComponentModel.DataAnnotations;

namespace SportsPlatform.Auth.Core.DTOs.Request;

public class UpdateTeamRequest
{
    [MaxLength(100)]
    public string? TeamName { get; set; }

    public Guid? CategoryId { get; set; }

    public string? ImageUrl { get; set; }
}
