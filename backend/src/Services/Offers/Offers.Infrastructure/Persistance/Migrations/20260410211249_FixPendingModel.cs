using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace HolidAI.Services.Offers.Infrastructure.Persistance.Migrations;

/// <summary>
/// Pierwotna wersja błędnie usuwała kolumny z Offers (wygenerowana przy złym wykryciu modelu EF).
/// Up/Down są puste — migracja pozostaje w łańcuchu dla baz, które mają już wpis w __EFMigrationsHistory.
/// Uszkodzone bazy naprawia migracja <see cref="RestoreOffersBusinessColumns"/>.
/// </summary>
public partial class FixPendingModel : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder)
    {
    }

    protected override void Down(MigrationBuilder migrationBuilder)
    {
    }
}
