using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace VitorlasWebAPI.Migrations
{
    /// <inheritdoc />
    public partial class sqlitelocal_migration_946 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Hajok",
                columns: table => new
                {
                    Regiszter = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    Nev = table.Column<string>(type: "TEXT", nullable: false),
                    Tipus = table.Column<string>(type: "TEXT", nullable: false),
                    Utas = table.Column<int>(type: "INTEGER", nullable: false),
                    Dij = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Hajok", x => x.Regiszter);
                });

            migrationBuilder.CreateTable(
                name: "Turak",
                columns: table => new
                {
                    Id = table.Column<int>(type: "INTEGER", nullable: false)
                        .Annotation("Sqlite:Autoincrement", true),
                    HajoRegiszter = table.Column<int>(type: "INTEGER", nullable: false),
                    Nap = table.Column<int>(type: "INTEGER", nullable: false),
                    Szemely = table.Column<int>(type: "INTEGER", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Turak", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Turak_Hajok_HajoRegiszter",
                        column: x => x.HajoRegiszter,
                        principalTable: "Hajok",
                        principalColumn: "Regiszter",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Turak_HajoRegiszter",
                table: "Turak",
                column: "HajoRegiszter");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "Turak");

            migrationBuilder.DropTable(
                name: "Hajok");
        }
    }
}
