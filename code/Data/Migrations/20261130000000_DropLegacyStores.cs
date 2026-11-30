using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;

namespace Koi.Web.Data.Migrations;

[DbContext(typeof(ApplicationDbContext))]
[Migration("20261130000000_DropLegacyStores")]
public partial class DropLegacyStores : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "Stores");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Stores",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                Phone = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                Hours = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                Address = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                CityId = table.Column<Guid>(type: "uuid", nullable: true),
                Photo = table.Column<string>(type: "character varying(500)", maxLength: 500, nullable: false),
                NavigationUrl = table.Column<string>(type: "character varying(2000)", maxLength: 2000, nullable: false),
                AcceptsOrders = table.Column<bool>(type: "boolean", nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                Revision = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Stores", x => x.Id);
                table.ForeignKey(
                    name: "FK_Stores_StoreCities_CityId",
                    column: x => x.CityId,
                    principalTable: "StoreCities",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Restrict);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Stores_CityId",
            table: "Stores",
            column: "CityId");
    }
}
