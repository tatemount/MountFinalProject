using System.ComponentModel.DataAnnotations;

namespace MountFinalProject.Models;

public class Resort
{
    public int Id { get; set; }

    [Required, StringLength(100)]
    public string Name { get; set; } = "";

    [StringLength(50)]
    public string Region { get; set; } = "";

    public int VerticalDropFeet { get; set; }
    public int SkiableAcres { get; set; }
    public int AvgSnowfallInches { get; set; }

    [StringLength(20)]
    public string Difficulty { get; set; } = "";   // Beginner, Intermediate, Expert

    public bool IHaveVisited { get; set; }

    [Range(1, 10)]
    public int MyRating { get; set; }

    public string Notes { get; set; } = "";
}