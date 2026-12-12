using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FinCore.CustomerService.Migrations
{
    /// <inheritdoc />
    public partial class RenameAdderessToAddress : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Adderess",
                table: "Customers",
                newName: "Address");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "Address",
                table: "Customers",
                newName: "Adderess");
        }
    }
}
