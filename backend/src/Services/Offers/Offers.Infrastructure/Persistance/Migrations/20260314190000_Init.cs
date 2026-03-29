using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Migrations;

public partial class Init : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Offers",
            columns: table => new
            {
                Id = table.Column<long>(type: "bigint", nullable: false)
                    .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                DepartureDate = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DurationDays = table.Column<int>(type: "integer", nullable: false),
                HotelName = table.Column<string>(type: "text", nullable: false),
                HotelStars = table.Column<int>(type: "integer", nullable: false),
                PassportRequired = table.Column<bool>(type: "boolean", nullable: false),
                Price = table.Column<decimal>(type: "numeric", nullable: false),
                Currency = table.Column<string>(type: "text", nullable: false),
                Destination_Country = table.Column<string>(type: "text", nullable: false),
                Destination_City = table.Column<string>(type: "text", nullable: false),
                Destination_Street = table.Column<string>(type: "text", nullable: false),
                Destination_PostalCode = table.Column<string>(type: "text", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP"),
                UpdatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DeletedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Offers", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "UserFavorites",
            columns: table => new
            {
                UserId = table.Column<long>(type: "bigint", nullable: false),
                OfferId = table.Column<long>(type: "bigint", nullable: false),
                CreatedAt = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false, defaultValueSql: "CURRENT_TIMESTAMP")
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_UserFavorites", x => new { x.UserId, x.OfferId });
                table.ForeignKey(
                    name: "FK_UserFavorites_Offers_OfferId",
                    column: x => x.OfferId,
                    principalTable: "Offers",
                    principalColumn: "Id",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_UserFavorites_OfferId",
            table: "UserFavorites",
            column: "OfferId");
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(name: "UserFavorites");
        migrationBuilder.DropTable(name: "Offers");
    }
}
