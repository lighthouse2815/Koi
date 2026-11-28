using Microsoft.EntityFrameworkCore.Migrations;

namespace Koi.Web.Data.Migrations;

public partial class UseStaticPublicContent : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // Retain the previous content tables so existing edits can still be recovered.
        migrationBuilder.DropForeignKey(
            name: "FK_Orders_Stores_StoreId",
            table: "Orders");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddForeignKey(
            name: "FK_Orders_Stores_StoreId",
            table: "Orders",
            column: "StoreId",
            principalTable: "Stores",
            principalColumn: "Id",
            onDelete: ReferentialAction.SetNull);
    }
}
