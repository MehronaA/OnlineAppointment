using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineAppointment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangedTablesName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateIndex(
                name: "IX_User_DoctorId",
                table: "User",
                column: "DoctorId",
                unique: true);

            migrationBuilder.AddForeignKey(
                name: "FK_User_Doctors_DoctorId",
                table: "User",
                column: "DoctorId",
                principalTable: "Doctors",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_User_Doctors_DoctorId",
                table: "User");

            migrationBuilder.DropIndex(
                name: "IX_User_DoctorId",
                table: "User");
        }
    }
}
