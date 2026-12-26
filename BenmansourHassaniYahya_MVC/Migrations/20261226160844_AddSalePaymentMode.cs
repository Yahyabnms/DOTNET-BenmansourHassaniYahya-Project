using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BenmansourHassaniYahya_MVC.Migrations
{
    /// <inheritdoc />
    public partial class AddSalePaymentMode : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<string>(
                name: "ModePaiement",
                table: "Ventes",
                type: "nvarchar(30)",
                maxLength: 30,
                nullable: false,
                defaultValue: "Espèces");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropColumn(
                name: "ModePaiement",
                table: "Ventes");
        }
    }
}
