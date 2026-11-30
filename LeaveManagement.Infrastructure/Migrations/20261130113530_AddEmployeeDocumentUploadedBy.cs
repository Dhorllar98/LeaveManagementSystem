using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace LeaveManagement.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class AddEmployeeDocumentUploadedBy : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeDocuments_Users_UserId",
                table: "EmployeeDocuments");

            migrationBuilder.AddColumn<Guid>(
                name: "UploadedById",
                table: "EmployeeDocuments",
                type: "uuid",
                nullable: false,
                defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

            migrationBuilder.CreateIndex(
                name: "IX_EmployeeDocuments_UploadedById",
                table: "EmployeeDocuments",
                column: "UploadedById");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeDocuments_Users_UploadedById",
                table: "EmployeeDocuments",
                column: "UploadedById",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeDocuments_Users_UserId",
                table: "EmployeeDocuments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Restrict);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeDocuments_Users_UploadedById",
                table: "EmployeeDocuments");

            migrationBuilder.DropForeignKey(
                name: "FK_EmployeeDocuments_Users_UserId",
                table: "EmployeeDocuments");

            migrationBuilder.DropIndex(
                name: "IX_EmployeeDocuments_UploadedById",
                table: "EmployeeDocuments");

            migrationBuilder.DropColumn(
                name: "UploadedById",
                table: "EmployeeDocuments");

            migrationBuilder.AddForeignKey(
                name: "FK_EmployeeDocuments_Users_UserId",
                table: "EmployeeDocuments",
                column: "UserId",
                principalTable: "Users",
                principalColumn: "Id",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
