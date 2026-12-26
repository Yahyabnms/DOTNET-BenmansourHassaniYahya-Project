using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BenmansourHassaniYahya_MVC.Migrations
{
    /// <inheritdoc />
    public partial class AddSettingsLoginHistory : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "HistoriquesConnexion",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: false),
                    Date = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Reussie = table.Column<bool>(type: "bit", nullable: false),
                    AdresseIp = table.Column<string>(type: "nvarchar(64)", maxLength: 64, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistoriquesConnexion", x => x.Id);
                });

            migrationBuilder.CreateIndex(
                name: "IX_HistoriquesConnexion_Date",
                table: "HistoriquesConnexion",
                column: "Date");

            migrationBuilder.CreateIndex(
                name: "IX_HistoriquesConnexion_Email",
                table: "HistoriquesConnexion",
                column: "Email");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "HistoriquesConnexion");
        }
    }
}
