using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MountFinalProject.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Resorts",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    VerticalDropFeet = table.Column<int>(type: "int", nullable: false),
                    SkiableAcres = table.Column<int>(type: "int", nullable: false),
                    AvgSnowfallInches = table.Column<int>(type: "int", nullable: false),
                    Difficulty = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IHaveVisited = table.Column<bool>(type: "bit", nullable: false),
                    MyRating = table.Column<int>(type: "int", nullable: false),
                    Notes = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Resorts", x => x.Id);
                });

            migrationBuilder.InsertData(
                table: "Resorts",
                columns: new[] { "Id", "AvgSnowfallInches", "Difficulty", "IHaveVisited", "MyRating", "Name", "Notes", "Region", "SkiableAcres", "VerticalDropFeet" },
                values: new object[,]
                {
                    { 1, 354, "Intermediate", false, 9, "Vail", "Famous Back Bowls. Bucket-list trip.", "Colorado", 5317, 3450 },
                    { 2, 353, "Intermediate", false, 8, "Breckenridge", "Great town, lots of terrain variety.", "Colorado", 2908, 3398 },
                    { 3, 458, "Expert", false, 10, "Jackson Hole", "Steep and legendary.", "Wyoming", 2500, 4139 },
                    { 4, 540, "Expert", true, 10, "Alta", "Skiers only, and the powder is unreal.", "Utah", 2614, 2538 },
                    { 5, 355, "Beginner", true, 8, "Park City", "Huge, and good for mixed-ability groups.", "Utah", 7300, 3226 }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Resorts");
        }
    }
}
