# Szkielet HolidAI – mikroserwisy

**Target framework:** .NET 10 (LTS, wsparcie do listopada 2028). Wszystkie projekty używają `net10.0`.

## Szybki przegląd struktury

```
backend/
├── docs/
│   ├── ARCHITECTURE.md    ← Pełne uzasadnienie (książki, wzorce, źródła)
│   └── README-SZKIELET.md ← Ten plik
├── HolidAI.Microservices.sln
└── src/
    ├── ApiGateways/
    │   └── HolidAI.ApiGateway/          # Brama API (Ocelot/YARP)
    ├── BuildingBlocks/
    │   ├── Common/                      # Wspólne: wyjątki, extensions
    │   └── EventBus/
    │       ├── EventBus.Abstractions/   # Kontrakt eventów
    │       └── EventBus.RabbitMQ/       # Implementacja RabbitMQ
    └── Services/
        ├── Identity/                    # Bounded Context: Tożsamość
        │   ├── Identity.API
        │   ├── Identity.Application
        │   ├── Identity.Domain
        │   └── Identity.Infrastructure
        ├── Offers/                      # Bounded Context: Oferty
        │   ├── Offers.API
        │   ├── Offers.Application
        │   ├── Offers.Domain
        │   └── Offers.Infrastructure
        ├── Destinations/                # Bounded Context: Katalog destynacji
        │   ├── Destinations.API
        │   ├── Destinations.Application
        │   ├── Destinations.Domain
        │   └── Destinations.Infrastructure
        ├── Recommendations/            # Bounded Context: Rekomendacje (AI)
        │   ├── Recommendations.API
        │   ├── Recommendations.Application
        │   ├── Recommendations.Domain
        │   └── Recommendations.Infrastructure
        └── Notifications/               # Bounded Context: Powiadomienia
            ├── Notifications.API
            ├── Notifications.Application
            ├── Notifications.Domain
            └── Notifications.Infrastructure
```

## Bazy danych i connection stringi

**Tak** – każdy serwis ma **własną bazę** i **własny connection string** (wzorzec database per service). Connection stringi są w `appsettings.json` / `appsettings.Development.json` w każdym projekcie **API**. Szczegóły i tworzenie baz: **docs/DATABASES.md**.

## Wymagania

- **.NET 10 SDK** (projekty targetują `net10.0`). Pobierz: [dotnet.microsoft.com/download](https://dotnet.microsoft.com/download). Sprawdzenie: `dotnet --version` (powinno być 10.x.x).

## Budowanie

```bash
cd backend
dotnet restore HolidAI.Microservices.sln
dotnet build HolidAI.Microservices.sln
```

## Uruchomienie pojedynczego serwisu (przykład)

```bash
dotnet run --project src/Services/Offers/Offers.API/Offers.API.csproj
```

## Dlaczego tak jest – źródła

Szczegóły w **docs/ARCHITECTURE.md**: zasady z Microsoft „.NET Microservices” (eBook), eShopOnContainers, Martina Fowlera i Sama Newmana („Building Microservices”), DDD (Bounded Context), wzorzec database-per-service.
