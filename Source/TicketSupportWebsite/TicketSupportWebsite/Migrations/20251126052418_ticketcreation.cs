using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace TicketSupportWebsite.Migrations
{
    /// <inheritdoc />
    public partial class ticketcreation : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketCategory_CategoryID",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketPriority_PriorityID",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketStatus_StatusID",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_CategoryID",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_PriorityID",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_StatusID",
                table: "Tickets");

            migrationBuilder.AddColumn<int>(
                name: "TicketCategoryCategoryID",
                table: "Tickets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TicketPriorityPriorityID",
                table: "Tickets",
                type: "int",
                nullable: true);

            migrationBuilder.AddColumn<int>(
                name: "TicketStatusStatusID",
                table: "Tickets",
                type: "int",
                nullable: true);

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(450)",
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(128)",
                oldMaxLength: 128);

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TicketCategoryCategoryID",
                table: "Tickets",
                column: "TicketCategoryCategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TicketPriorityPriorityID",
                table: "Tickets",
                column: "TicketPriorityPriorityID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_TicketStatusStatusID",
                table: "Tickets",
                column: "TicketStatusStatusID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketCategory_TicketCategoryCategoryID",
                table: "Tickets",
                column: "TicketCategoryCategoryID",
                principalTable: "TicketCategory",
                principalColumn: "CategoryID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketPriority_TicketPriorityPriorityID",
                table: "Tickets",
                column: "TicketPriorityPriorityID",
                principalTable: "TicketPriority",
                principalColumn: "PriorityID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketStatus_TicketStatusStatusID",
                table: "Tickets",
                column: "TicketStatusStatusID",
                principalTable: "TicketStatus",
                principalColumn: "StatusID");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketCategory_TicketCategoryCategoryID",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketPriority_TicketPriorityPriorityID",
                table: "Tickets");

            migrationBuilder.DropForeignKey(
                name: "FK_Tickets_TicketStatus_TicketStatusStatusID",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_TicketCategoryCategoryID",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_TicketPriorityPriorityID",
                table: "Tickets");

            migrationBuilder.DropIndex(
                name: "IX_Tickets_TicketStatusStatusID",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "TicketCategoryCategoryID",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "TicketPriorityPriorityID",
                table: "Tickets");

            migrationBuilder.DropColumn(
                name: "TicketStatusStatusID",
                table: "Tickets");

            migrationBuilder.AlterColumn<string>(
                name: "Name",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserTokens",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "ProviderKey",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.AlterColumn<string>(
                name: "LoginProvider",
                table: "AspNetUserLogins",
                type: "nvarchar(128)",
                maxLength: 128,
                nullable: false,
                oldClrType: typeof(string),
                oldType: "nvarchar(450)");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_CategoryID",
                table: "Tickets",
                column: "CategoryID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_PriorityID",
                table: "Tickets",
                column: "PriorityID");

            migrationBuilder.CreateIndex(
                name: "IX_Tickets_StatusID",
                table: "Tickets",
                column: "StatusID");

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketCategory_CategoryID",
                table: "Tickets",
                column: "CategoryID",
                principalTable: "TicketCategory",
                principalColumn: "CategoryID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketPriority_PriorityID",
                table: "Tickets",
                column: "PriorityID",
                principalTable: "TicketPriority",
                principalColumn: "PriorityID",
                onDelete: ReferentialAction.Cascade);

            migrationBuilder.AddForeignKey(
                name: "FK_Tickets_TicketStatus_StatusID",
                table: "Tickets",
                column: "StatusID",
                principalTable: "TicketStatus",
                principalColumn: "StatusID",
                onDelete: ReferentialAction.Cascade);
        }
    }
}
