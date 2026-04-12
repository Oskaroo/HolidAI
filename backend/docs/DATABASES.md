# Bazy danych i connection stringi – HolidAI

## Zasada: jedna baza na serwis

Zgodnie z wzorcem **database per service** ([microservices.io](https://microservices.io/patterns/data/database-per-service.html), Microsoft eBook):

- **Każdy mikroserwis** ma **własną bazę danych**.
- Żaden inny serwis **nie łączy się** do tej bazy – dostęp tylko przez API lub eventy.
- Dzięki temu serwisy są niezależne (deploy, schemat, technologia).

## Gdzie jest connection string?

Connection string jest w **projekcie API** danego serwisu (np. `Offers.API`), w plikach:

- `appsettings.json` – wartość domyślna
- `appsettings.Development.json` – nadpisuje w dev

Klucz w każdym serwisie: **`ConnectionStrings:DefaultConnection`**.

Projekt **Infrastructure** nie ma własnego `appsettings` – dostaje connection string przez **DI**: w `Program.cs` (API) odczytujesz `Configuration["ConnectionStrings:DefaultConnection"]` i rejestrujesz `DbContext` z tym connection stringiem. Infrastructure tylko przyjmuje `DbContext` lub connection string w konstruktorze.

## Przypisanie serwis → baza (dev)

| Serwis        | Nazwa bazy (dev)     | Connection string w API          |
|---------------|----------------------|-----------------------------------|
| Identity      | `HolidAI_IdentityDb`  | `ConnectionStrings:DefaultConnection` |
| Offers        | `HolidAI_OffersDb`   | `ConnectionStrings:DefaultConnection` |
| Destinations  | `HolidAI_DestinationsDb` | `ConnectionStrings:DefaultConnection` |
| Recommendations | `HolidAI_RecommendationsDb` | `ConnectionStrings:DefaultConnection` |
| Notifications | `HolidAI_NotificationsDb` | `ConnectionStrings:DefaultConnection` |

Na devie możesz mieć **jedną instancję SQL Servera** (np. LocalDB lub Docker) i **wiele baz** – każda nazwa jak w tabeli powyżej.

## Tworzenie baz

**Opcja 1 – EF Core tworzy bazę przy starcie (szybki start)**  
W rejestracji `DbContext` w Infrastructure/API możesz użyć:

```csharp
context.Database.EnsureCreated();
```

To tworzy bazę i tabele, jeśli nie istnieją. Nadaje się do wczesnego devu; w produkcji zwykle używa się **migracji**.

**Opcja 2 – migracje EF Core (zalecane gdy masz już encje)**  
W katalogu projektu **API** (bo tam jest referencja do Infrastructure, który ma DbContext):

```bash
dotnet ef migrations add InitialCreate --project src/Services/Offers/Offers.Infrastructure --startup-project src/Services/Offers/Offers.API
dotnet ef database update --project src/Services/Offers/Offers.Infrastructure --startup-project src/Services/Offers/Offers.API
```

Powtórz dla każdego serwisu (Identity, Destinations, Recommendations, Notifications), zmieniając ścieżki `--project` i `--startup-project`.

Bazy zostaną utworzone na serwerze z connection stringa z `appsettings` danego API.

## Nadpisywanie connection stringa

- **User Secrets (dev):** w katalogu API: `dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=...;Database=..."`
- **Zmienne środowiskowe:** np. `ConnectionStrings__DefaultConnection=...` (podwójne `__` w .NET Config).
- **Produkcja:** zawsze przez zmienne środowiskowe lub vault, **nie** commituj hasła do repo.

## Podsumowanie

1. Tak – zanim zaczniesz encje, potrzebujesz **zdecydować, które serwisy mają persystencję** (wszystkie powyżej mają już placeholder bazy).
2. Connection stringi są **w każdym API** w `appsettings`; Infrastructure tylko je **wykorzystuje** przez DI.
3. Bazy możesz **stworzyć** migracjami EF Core per serwis albo na start `EnsureCreated()` (tylko dev).
4. W devie **jedna instancja PostgreSQL, wiele baz** (HolidAI_IdentityDb, HolidAI_OffersDb, itd.) jest w porządku.
