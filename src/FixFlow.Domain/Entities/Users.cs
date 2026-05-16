using System.ComponentModel.DataAnnotations;
using FixFlow.Domain.Enums;

namespace FixFlow.Domain.Entities;

public class User
{
    public int Id { get; set; }

    [Required, MaxLength(100)]
    public string FullName { get; set; } = string.Empty;

    [Required, EmailAddress, MaxLength(150)]
    public string Email { get; set; } = string.Empty;

    [MaxLength(20)]
    public string? PhoneNumber { get; set; }

    // BCrypt-hashed password
    [Required]
    public string PasswordHash { get; set; } = string.Empty;

    public UserRole Role { get; set; } = UserRole.Tenant;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    // Navigation
    public ICollection<Property> Properties { get; set; } = new List<Property>();
    public ICollection<MaintenanceRequest> Requests { get; set; } = new List<MaintenanceRequest>();
}