using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace prestamist.Migrations
{
    /// <inheritdoc />
    public partial class indexClientNameNotUnique : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_Payments_Ticket",
                table: "Payments",
                column: "Ticket",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Loans_Ticket",
                table: "Loans",
                column: "Ticket",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_ExchangeRates_FromCurrency_ToCurrency",
                table: "ExchangeRates",
                columns: new[] { "FromCurrency", "ToCurrency" },
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Document",
                table: "Clients",
                column: "Document",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Clients_Name",
                table: "Clients",
                column: "Name");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Payments_Ticket",
                table: "Payments");

            migrationBuilder.DropIndex(
                name: "IX_Loans_Ticket",
                table: "Loans");

            migrationBuilder.DropIndex(
                name: "IX_ExchangeRates_FromCurrency_ToCurrency",
                table: "ExchangeRates");

            migrationBuilder.DropIndex(
                name: "IX_Clients_Document",
                table: "Clients");

            migrationBuilder.DropIndex(
                name: "IX_Clients_Name",
                table: "Clients");
        }
    }
}
