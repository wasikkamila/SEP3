using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace DataServer.Migrations
{
    /// <inheritdoc />
    public partial class AddRegisteredByUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.AddColumn<int>(
                name: "RegisteredByUserId",
                table: "Parcel",
                type: "integer",
                nullable: false,
                defaultValue: 0);

            migrationBuilder.CreateIndex(
                name: "IX_Parcel_RegisteredByUserId",
                table: "Parcel",
                column: "RegisteredByUserId");

            migrationBuilder.AddForeignKey(
                name: "FK_Parcel_Employee_RegisteredByUserId",
                table: "Parcel",
                column: "RegisteredByUserId",
                principalTable: "Employee",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Parcel_Employee_RegisteredByUserId",
                table: "Parcel");

            migrationBuilder.DropIndex(
                name: "IX_Parcel_RegisteredByUserId",
                table: "Parcel");

            migrationBuilder.DropColumn(
                name: "RegisteredByUserId",
                table: "Parcel");
        }
    }
}
