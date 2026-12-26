using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace BenmansourHassaniYahya_MVC.Migrations
{
    /// <inheritdoc />
    public partial class AddMedicinePricingAndSupplier : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "FournisseurId",
                table: "Medicaments",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<decimal>(
                name: "PrixAchat",
                table: "Medicaments",
                type: "decimal(18,2)",
                nullable: false,
                defaultValue: 0m);

            migrationBuilder.CreateIndex(
                name: "IX_Medicaments_FournisseurId",
                table: "Medicaments",
                column: "FournisseurId");

            migrationBuilder.AddForeignKey(
                name: "FK_Medicaments_Fournisseurs_FournisseurId",
                table: "Medicaments",
                column: "FournisseurId",
                principalTable: "Fournisseurs",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Medicaments_Fournisseurs_FournisseurId",
                table: "Medicaments");

            migrationBuilder.DropIndex(
                name: "IX_Medicaments_FournisseurId",
                table: "Medicaments");

            migrationBuilder.DropColumn(
                name: "FournisseurId",
                table: "Medicaments");

            migrationBuilder.DropColumn(
                name: "PrixAchat",
                table: "Medicaments");
        }
    }
}
