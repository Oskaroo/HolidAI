using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Migrations;

public partial class AddOfferUrl : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<string>(
            name: "Url",
            table: "Offers",
            type: "character varying(2048)",
            maxLength: 2048,
            nullable: false,
            defaultValue: "");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "Url",
            table: "Offers");
    }
}
