using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace KR_4.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreate : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Cities",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Region = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    Population = table.Column<long>(type: "bigint", nullable: false),
                    History = table.Column<string>(type: "nvarchar(600)", maxLength: 600, nullable: false),
                    CoatOfArmsPath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Cities", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Attractions",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Name = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    History = table.Column<string>(type: "nvarchar(1000)", maxLength: 1000, nullable: false),
                    WorkingHours = table.Column<string>(type: "nvarchar(120)", maxLength: 120, nullable: false),
                    PhotoPath = table.Column<string>(type: "nvarchar(300)", maxLength: 300, nullable: false),
                    TicketPrice = table.Column<string>(type: "nvarchar(80)", maxLength: 80, nullable: false),
                    CityId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Attractions", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Attractions_Cities_CityId",
                        column: x => x.CityId,
                        principalTable: "Cities",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.InsertData(
                table: "Cities",
                columns: new[] { "Id", "CoatOfArmsPath", "History", "Name", "PhotoPath", "Population", "Region" },
                values: new object[,]
                {
                    { 1, "https://upload.wikimedia.org/wikipedia/commons/thumb/b/bb/Coat_of_Arms_of_Moscow.svg/512px-Coat_of_Arms_of_Moscow.svg.png", "Moscow is the capital of Russia, one of the largest cultural and political centers in Eastern Europe, with a long history dating back to the 12th century.", "Moscow", "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a0/Moscow_Montage_2016.png/1280px-Moscow_Montage_2016.png", 13104177L, "Central Federal District" },
                    { 2, "https://upload.wikimedia.org/wikipedia/commons/thumb/c/c1/Coat_of_Arms_of_Saint_Petersburg.svg/512px-Coat_of_Arms_of_Saint_Petersburg.svg.png", "Saint Petersburg was founded by Peter the Great in 1703 and became one of the main architectural and museum capitals of Russia.", "Saint Petersburg", "https://upload.wikimedia.org/wikipedia/commons/thumb/c/cd/Saint_Petersburg_Montage_2016.png/1280px-Saint_Petersburg_Montage_2016.png", 5601911L, "Northwestern Federal District" },
                    { 3, "https://upload.wikimedia.org/wikipedia/commons/thumb/a/a6/Coat_of_Arms_of_Kazan_%28Tatarstan%29.svg/512px-Coat_of_Arms_of_Kazan_%28Tatarstan%29.svg.png", "Kazan is one of the oldest cities in Russia, known for its multicultural heritage, historical architecture and a unique combination of Tatar and Russian traditions.", "Kazan", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/79/Kazan_collage_2016.png/1280px-Kazan_collage_2016.png", 1318604L, "Republic of Tatarstan" }
                });

            migrationBuilder.InsertData(
                table: "Attractions",
                columns: new[] { "Id", "CityId", "Description", "History", "Name", "PhotoPath", "TicketPrice", "WorkingHours" },
                values: new object[,]
                {
                    { 1, 1, "The central square of Moscow with iconic historical landmarks.", "Red Square has been the main square of Moscow for centuries. It connects the Kremlin, Saint Basil's Cathedral and the State Historical Museum.", "Red Square", "https://upload.wikimedia.org/wikipedia/commons/thumb/f/f3/Spasskaya_Tower_and_St._Basil%27s_Cathedral.jpg/1280px-Spasskaya_Tower_and_St._Basil%27s_Cathedral.jpg", "Free", "Open daily, 24/7" },
                    { 2, 1, "One of the main museums of Russian fine art.", "The Tretyakov Gallery was founded by Pavel Tretyakov and preserves one of the richest collections of Russian art from icon painting to the avant-garde.", "Tretyakov Gallery", "https://upload.wikimedia.org/wikipedia/commons/thumb/5/5d/TretyakovGallery2010.jpg/1280px-TretyakovGallery2010.jpg", "From 700 RUB", "Tue-Sun, 10:00-18:00" },
                    { 3, 2, "A world-famous museum located in the Winter Palace.", "The Hermitage was founded in 1764 and today holds one of the largest collections of art and world culture.", "Hermitage Museum", "https://upload.wikimedia.org/wikipedia/commons/thumb/7/79/Winter_Palace_Panorama_2003.jpg/1280px-Winter_Palace_Panorama_2003.jpg", "From 500 RUB", "Tue-Sun, 11:00-18:00" },
                    { 4, 2, "A palace and park ensemble famous for its fountains.", "Peterhof was created as a ceremonial imperial residence and is often called the Russian Versailles.", "Peterhof", "https://upload.wikimedia.org/wikipedia/commons/thumb/4/4b/Grand_Cascade_in_Peterhof.jpg/1280px-Grand_Cascade_in_Peterhof.jpg", "From 750 RUB", "Daily, 09:00-20:00" },
                    { 5, 3, "A UNESCO heritage fortress with mosques and cathedrals.", "The Kazan Kremlin reflects the layered history of the Volga region and includes the Kul Sharif Mosque and the Annunciation Cathedral.", "Kazan Kremlin", "https://upload.wikimedia.org/wikipedia/commons/thumb/e/ee/Kazan_Kremlin_08-2016_img3.jpg/1280px-Kazan_Kremlin_08-2016_img3.jpg", "Free", "Daily, 08:00-22:00" },
                    { 6, 3, "A popular pedestrian street with cafes and historical buildings.", "Bauman Street is one of the oldest streets in Kazan and today serves as a lively center for tourists and local city events.", "Bauman Street", "https://upload.wikimedia.org/wikipedia/commons/thumb/1/1d/Bauman_Street%2C_Kazan.jpg/1280px-Bauman_Street%2C_Kazan.jpg", "Free", "Open daily, 24/7" }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Attractions_CityId",
                table: "Attractions",
                column: "CityId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Attractions");

            migrationBuilder.DropTable(
                name: "Cities");
        }
    }
}
