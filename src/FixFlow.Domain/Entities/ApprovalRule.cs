using System.ComponentModel.DataAnnotations;
using FixFlow.Domain.Enums;

namespace FixFlow.Domain.Entities;

/// <summary>
/// Predefined rule used by admins/landlords when deciding to approve a request.
/// Example: "Auto-approve any Urgent plumbing issue".
/// </summary>
public class ApprovalRule
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    public RequestPriority MinimumPriority { get; set; } = RequestPriority.Low;

    public bool AutoApprove { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}