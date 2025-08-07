using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Elite_Services_Hub.Migrations
{
    /// <inheritdoc />
    public partial class Createenums3 : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_Roles_RoleId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "RoleId",
                table: "AspNetUsers",
                newName: "ApplicationUserTypeId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_RoleId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_ApplicationUserTypeId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_ApplicationUserType_ApplicationUserTypeId",
                table: "AspNetUsers",
                column: "ApplicationUserTypeId",
                principalTable: "ApplicationUserType",
                principalColumn: "ApplicationUserTypeId",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_AspNetUsers_ApplicationUserType_ApplicationUserTypeId",
                table: "AspNetUsers");

            migrationBuilder.RenameColumn(
                name: "ApplicationUserTypeId",
                table: "AspNetUsers",
                newName: "RoleId");

            migrationBuilder.RenameIndex(
                name: "IX_AspNetUsers_ApplicationUserTypeId",
                table: "AspNetUsers",
                newName: "IX_AspNetUsers_RoleId");

            migrationBuilder.AddForeignKey(
                name: "FK_AspNetUsers_Roles_RoleId",
                table: "AspNetUsers",
                column: "RoleId",
                principalTable: "Roles",
                principalColumn: "RoleId",
                onDelete: ReferentialAction.Restrict);
        }
    }
}
