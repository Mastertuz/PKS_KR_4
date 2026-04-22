using System.ComponentModel.DataAnnotations;

namespace TourGuide.Models;

public class Attraction
{
    public int Id { get; set; }

    [Required]
    [StringLength(150)]
    public string Name { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string Description { get; set; } = string.Empty;

    [Required]
    [StringLength(1000)]
    public string History { get; set; } = string.Empty;

    [Required]
    [StringLength(120)]
    public string WorkingHours { get; set; } = string.Empty;

    [Required]
    [StringLength(300)]
    public string PhotoPath { get; set; } = string.Empty;

    [Required]
    [StringLength(80)]
    public string TicketPrice { get; set; } = string.Empty;

    public int CityId { get; set; }
    public City? City { get; set; }
}
