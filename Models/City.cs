using System.ComponentModel.DataAnnotations;

namespace TourGuide.Models;

public class City
{
    public int Id { get; set; }

    [Required]
    [StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string Region { get; set; } = string.Empty;

    [Range(1, long.MaxValue)]
    public long Population { get; set; }

    [Required]
    [StringLength(600)]
    public string History { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string CoatOfArmsPath { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string PhotoPath { get; set; } = string.Empty;

    public List<Attraction> Attractions { get; set; } = new();
}
