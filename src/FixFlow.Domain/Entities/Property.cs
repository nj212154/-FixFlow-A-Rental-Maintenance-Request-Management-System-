using System.ComponentModel.DataAnnotations;

namespace FixFlow.Domain.Entities;

public class Property
{
    public int Id { get; set; }

    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required, MaxLength(250)]
    public string Address { get; set; } = string.Empty;

    [MaxLength(500)]
    public string? Description { get; set; }

    // Owner / landlord
    public int OwnerId { get; set; }
    public User? Owner { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public ICollection<MaintenanceRequest> Requests { get; set; } = new List<MaintenanceRequest>();
}