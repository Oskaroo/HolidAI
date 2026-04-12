using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Migrations;

/// <summary>
/// Przywraca kolumny biznesowe na „Offers”, jeśli zostały usunięte przez błędną pierwotną wersję FixPendingModel.
/// Używa IF NOT EXISTS — świeża baza po Init+AddOfferUrl nie jest zmieniana.
/// </summary>
public partial class RestoreOffersBusinessColumns : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.Sql(
            """
            ALTER TABLE "Offers" ADD COLUMN IF NOT EXISTS "Currency" text NOT NULL DEFAULT 'PLN';
            ALTER TABLE "Offers" ADD COLUMN IF NOT EXISTS "DepartureDate" timestamp with time zone NOT NULL DEFAULT TIMESTAMPTZ '2026-04-01 00:00:00+00';
            ALTER TABLE "Offers" ADD COLUMN IF NOT EXISTS "DurationDays" integer NOT NULL DEFAULT 7;
            ALTER TABLE "Offers" ADD COLUMN IF NOT EXISTS "HotelName" text NOT NULL DEFAULT '';
            ALTER TABLE "Offers" ADD COLUMN IF NOT EXISTS "HotelStars" integer NOT NULL DEFAULT 3;
            ALTER TABLE "Offers" ADD COLUMN IF NOT EXISTS "PassportRequired" boolean NOT NULL DEFAULT false;
            ALTER TABLE "Offers" ADD COLUMN IF NOT EXISTS "Price" numeric NOT NULL DEFAULT 0;
            ALTER TABLE "Offers" ALTER COLUMN "Currency" DROP DEFAULT;
            ALTER TABLE "Offers" ALTER COLUMN "DepartureDate" DROP DEFAULT;
            ALTER TABLE "Offers" ALTER COLUMN "DurationDays" DROP DEFAULT;
            ALTER TABLE "Offers" ALTER COLUMN "HotelName" DROP DEFAULT;
            ALTER TABLE "Offers" ALTER COLUMN "HotelStars" DROP DEFAULT;
            ALTER TABLE "Offers" ALTER COLUMN "PassportRequired" DROP DEFAULT;
            ALTER TABLE "Offers" ALTER COLUMN "Price" DROP DEFAULT;
            """);
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }
}
