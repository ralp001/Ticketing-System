using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Ticketing.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class ChangeofName : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropIndex(
                name: "IX_Users_Email",
                table: "Users");

            migrationBuilder.DropColumn(
                name: "Email",
                table: "Users");

            migrationBuilder.RenameColumn(
                name: "PasswordHash",
                table: "Users",
                newName: "UserEmail");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "TicketSubCategories",
                newName: "SubCategoryName");

            migrationBuilder.RenameColumn(
                name: "Subject",
                table: "Tickets",
                newName: "TicketSubject");

            migrationBuilder.RenameColumn(
                name: "Description",
                table: "Tickets",
                newName: "TicketDescription");

            migrationBuilder.RenameColumn(
                name: "Message",
                table: "TicketMessages",
                newName: "TicketMessageContent");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "TicketCategories",
                newName: "CategoryName");

            migrationBuilder.RenameColumn(
                name: "StoragePath",
                table: "TicketAttachments",
                newName: "AttachmentStoragePath");

            migrationBuilder.RenameColumn(
                name: "FileName",
                table: "TicketAttachments",
                newName: "AttachmentFileName");

            migrationBuilder.RenameColumn(
                name: "ContentType",
                table: "TicketAttachments",
                newName: "AttachmentContentType");

            migrationBuilder.RenameColumn(
                name: "Name",
                table: "Products",
                newName: "ProductName");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                column: "UserEmail",
                value: "support@ticketing.com");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                column: "UserEmail",
                value: "customer@ticketing.com");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.RenameColumn(
                name: "UserEmail",
                table: "Users",
                newName: "PasswordHash");

            migrationBuilder.RenameColumn(
                name: "SubCategoryName",
                table: "TicketSubCategories",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "TicketSubject",
                table: "Tickets",
                newName: "Subject");

            migrationBuilder.RenameColumn(
                name: "TicketDescription",
                table: "Tickets",
                newName: "Description");

            migrationBuilder.RenameColumn(
                name: "TicketMessageContent",
                table: "TicketMessages",
                newName: "Message");

            migrationBuilder.RenameColumn(
                name: "CategoryName",
                table: "TicketCategories",
                newName: "Name");

            migrationBuilder.RenameColumn(
                name: "AttachmentStoragePath",
                table: "TicketAttachments",
                newName: "StoragePath");

            migrationBuilder.RenameColumn(
                name: "AttachmentFileName",
                table: "TicketAttachments",
                newName: "FileName");

            migrationBuilder.RenameColumn(
                name: "AttachmentContentType",
                table: "TicketAttachments",
                newName: "ContentType");

            migrationBuilder.RenameColumn(
                name: "ProductName",
                table: "Products",
                newName: "Name");

            migrationBuilder.AddColumn<string>(
                name: "Email",
                table: "Users",
                type: "character varying(200)",
                maxLength: 200,
                nullable: false,
                defaultValue: "");

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("11111111-1111-1111-1111-111111111111"),
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "support@ticketing.com", "$2a$11$vdFQxa2pmwarUK8BucGgbula3rMlhjeBowTI08sfrd5ZVOr9UvaH2" });

            migrationBuilder.UpdateData(
                table: "Users",
                keyColumn: "Id",
                keyValue: new Guid("22222222-2222-2222-2222-222222222222"),
                columns: new[] { "Email", "PasswordHash" },
                values: new object[] { "customer@ticketing.com", "$2a$11$htaVtMMKhVoFsTfJMpEkEurEJIWQCycscJiCX1L5PD073JpvPMo76" });

            migrationBuilder.CreateIndex(
                name: "IX_Users_Email",
                table: "Users",
                column: "Email",
                unique: true);
        }
    }
}
