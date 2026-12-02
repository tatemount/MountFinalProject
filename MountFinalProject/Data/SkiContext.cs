using Microsoft.EntityFrameworkCore;
using MountFinalProject.Models;

namespace MountFinalProject.Data;

public class SkiContext : DbContext
{
    public SkiContext(DbContextOptions<SkiContext> options) : base(options) { }

    public DbSet<Resort> Resorts => Set<Resort>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Resort>().HasData(
            new Resort { Id = 1, Name = "Vail", Region = "Colorado", VerticalDropFeet = 3450, SkiableAcres = 5317, AvgSnowfallInches = 354, Difficulty = "Intermediate", IHaveVisited = false, MyRating = 9, Notes = "Famous Back Bowls. Bucket-list trip." },
            new Resort { Id = 2, Name = "Breckenridge", Region = "Colorado", VerticalDropFeet = 3398, SkiableAcres = 2908, AvgSnowfallInches = 353, Difficulty = "Intermediate", IHaveVisited = false, MyRating = 8, Notes = "Great town, lots of terrain variety." },
            new Resort { Id = 3, Name = "Jackson Hole", Region = "Wyoming", VerticalDropFeet = 4139, SkiableAcres = 2500, AvgSnowfallInches = 458, Difficulty = "Expert", IHaveVisited = false, MyRating = 10, Notes = "Steep and legendary." },
            new Resort { Id = 4, Name = "Alta", Region = "Utah", VerticalDropFeet = 2538, SkiableAcres = 2614, AvgSnowfallInches = 540, Difficulty = "Expert", IHaveVisited = true, MyRating = 10, Notes = "Skiers only, and the powder is unreal." },
            new Resort { Id = 5, Name = "Park City", Region = "Utah", VerticalDropFeet = 3226, SkiableAcres = 7300, AvgSnowfallInches = 355, Difficulty = "Beginner", IHaveVisited = true, MyRating = 8, Notes = "Huge, and good for mixed-ability groups." }
        );
    }
}