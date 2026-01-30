using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace OnlineAppointment.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddedNullableFieldDoctorIdToTableUser : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_Admins",
                table: "Admins");

            migrationBuilder.RenameTable(
                name: "Admins",
                newName: "User");

            migrationBuilder.RenameIndex(
                name: "IX_Admins_PhoneNumber",
                table: "User",
                newName: "IX_User_PhoneNumber");

            migrationBuilder.AddColumn<Guid>(
                name: "DoctorId",
                table: "User",
                type: "uuid",
                nullable: true);

            migrationBuilder.AddPrimaryKey(
                name: "PK_User",
                table: "User",
                column: "Id");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropPrimaryKey(
                name: "PK_User",
                table: "User");

            migrationBuilder.DropColumn(
                name: "DoctorId",
                table: "User");

            migrationBuilder.RenameTable(
                name: "User",
                newName: "Admins");

            migrationBuilder.RenameIndex(
                name: "IX_User_PhoneNumber",
                table: "Admins",
                newName: "IX_Admins_PhoneNumber");

            migrationBuilder.AddPrimaryKey(
                name: "PK_Admins",
                table: "Admins",
                column: "Id");
        }
    }
}
