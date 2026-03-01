# HolidAI – Architektura mikroserwisów (C# / .NET)

Dokument opisuje szkielet aplikacji HolidAI w oparciu o **zweryfikowane źródła**: książkę Microsoft „.NET Microservices: Architecture for Containerized .NET Applications”, wzorzec eShopOnContainers, oraz zasady z prac **Martina Fowlera** i **Sama Newmana** („Building Microservices”).

---

## 1. Czym jest architektura mikroserwisów (zgodnie ze źródłami)

**Martin Fowler** definiuje mikroserwisy jako *„zestaw małych serwisów, z których każdy działa we własnym procesie i komunikuje się lekkimi mechanizmami, często HTTP resource API”* ([Microservices Guide](https://martinfowler.com/microservices/)).

Kluczowe cechy (Fowler, Microsoft, Newman):

- **Komponentyzacja przez serwisy** – system składa się z niezależnych, wdrażalnych komponentów.
- **Organizacja wokół zdolności biznesowych** – nie „warstwa dostępu do danych”, lecz **Bounded Context** z DDD (np. „Zamówienia”, „Użytkownicy”, „Katalog”).
- **Niezależne wdrażanie** – każdy serwis można budować, testować i wdrażać osobno.
- **„Smart endpoints, dumb pipes”** – logika w serwisach; komunikacja prosta (HTTP, kolejki), bez zaawansowanego ESB.
- **Decentralizacja** – zarządzanie danymi i technologią per serwis (np. inna baza per kontekst).
- **Design for failure** – sieć i inne serwisy mogą być niedostępne; trzeba projektować pod obsługę błędów i eventual consistency.

---

## 2. Zasada: jeden Bounded Context ≈ jeden mikroserwis

W **Domain-Driven Design** (Eric Evans) **Bounded Context** to granica, wewnątrz której model domenowy ma spójne znaczenie i własną „ubiquitous language”.

W architekturze mikroserwisów (Microsoft, [Data sovereignty per microservice](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/architect-microservice-container-applications/data-sovereignty-per-microservice)):

- **Jeden Bounded Context = jeden (lub kilka powiązanych) mikroserwisów.**
- Każdy mikroserwis **własny model domenowy i własna baza danych** („database per service” – [microservices.io](https://microservices.io/patterns/data/database-per-service.html)).
- Dane serwisu są **prywatne** – inne serwisy korzystają z nich tylko przez **API** (REST/gRPC) lub **komunikację asynchroniczną** (kolejki, eventy).

Dlatego w HolidAI serwisy są podzielone według **kontekstów biznesowych** (Identity, Trips, Destinations, Recommendations, Notifications), a nie według warstw technicznych.

---

## 3. Rozkład katalogów – co gdzie i dlaczego

Struktura wzorowana na **eShopOnContainers** ([GitHub](https://github.com/dotnet-architecture/eShopOnContainers)) oraz wytycznych Microsoft.

```
backend/
├── src/
│   ├── ApiGateways/          # Brama API – jeden punkt wejścia dla klientów
│   ├── BuildingBlocks/       # Wspólne biblioteki (event bus, logowanie, zdrowie)
│   ├── Services/             # Mikroserwisy (jeden folder = jeden kontekst)
│   └── Tests/                # Testy integracyjne / funkcjonalne
├── docs/                     # Dokumentacja (ten plik)
└── HolidAI.sln
```

### 3.1 `ApiGateways/`

- **Co:** Brama API (np. Ocelot, YARP lub własna).
- **Po co:** Klient (web/mobile) mówi do **jednego** adresu; brama routuje żądania do właściwych mikroserwisów, agreguje odpowiedzi, często obsługuje auth.
- **Źródło:** Wzorzec API Gateway ([microservices.io](https://microservices.io/patterns/apigateway.html)), eShopOnContainers – folder `ApiGateways`.

### 3.2 `BuildingBlocks/`

- **Co:** Wspólne paczki używane przez wiele serwisów (EventBus, HealthChecks, Logging, Exceptions).
- **Po co:** Unikamy duplikacji; spójne zachowanie (np. format eventów, health endpoints). **Uwaga:** tu są tylko rzeczy naprawdę współdzielone; logika domenowa zostaje w serwisach.
- **Źródło:** eShopOnContainers – `BuildingBlocks` (EventBus, WebHostCustomization).

### 3.3 `Services/`

- **Co:** Jeden podfolder = jeden **Bounded Context** (jeden lub kilka projektów tworzących jeden mikroserwis).
- **Struktura pojedynczego serwisu** (np. `Services/Trips/`) – warstwy zgodne z **Clean Architecture** i eBookiem Microsoft:

```
Services/Trips/
├── Trips.API/                 # Warstwa prezentacji (HTTP) – punkt wejścia
├── Trips.Domain/             # Model domenowy (encje, value objects, events)
├── Trips.Application/        # (opcjonalnie) Use case’y, CQRS, porty
└── Trips.Infrastructure/     # Baza, HTTP do innych serwisów, kolejki
```

- **Dlaczego tak:**
  - **API** – jedyna warstwa „na zewnątrz”; kontrolery, middleware, konfiguracja hosta.
  - **Domain** – bez zależności od frameworków i bazy; czysta logika biznesowa (DDD: agregaty, value objects, domain events).
  - **Application** – orkiestracja use case’ów, CQRS (Commands/Queries), handlery; zależności tylko do Domain i abstrakcji (interfejsów).
  - **Infrastructure** – implementacje portów (np. `ITripRepository` → Entity Framework, wywołania HTTP, publikacja eventów).

Zależności kierują się **do środka**: API → Application → Domain; Infrastructure implementuje interfejsy z Application/Domain. (Clean Architecture, Uncle Bob; opis w eBooku Microsoft – „Implementing the microservice application layer using the Web API”.)

### 3.4 Zasady referencji (Clean wewnątrz serwisu, izolacja między serwisami)

**Wewnątrz każdego mikroserwisu** obowiązują zasady Clean Architecture:

| Warstwa        | Może referencjonować     | Nie referencjonuje        |
|----------------|--------------------------|----------------------------|
| **API**        | Application, Infrastructure | Domain (bezpośrednio)    |
| **Application**| Domain                   | API, Infrastructure        |
| **Domain**     | nic (zero zależności)    | —                          |
| **Infrastructure** | Application, Domain  | —                          |

**Między mikroserwisami:** żaden projekt w jednym serwisie **nie ma** referencji projektu z innego serwisu. Identity nie widzi Trips, Trips nie widzi Destinations itd. Komunikacja między serwisami odbywa się wyłącznie przez **HTTP/gRPC** (wywołania do API innego serwisu) lub **Event Bus** (asynchroniczne eventy). Dzięki temu serwisy można budować, wdrażać i skalować niezależnie.

### 3.5 `Tests/`

- **Co:** Testy integracyjne/funkcjonalne całych serwisów (np. testy API z testową bazą/kontenerami).
- **Po co:** Pewność, że kontrakt API i współpraca między warstwami działają; zgodne z praktyką eShopOnContainers (`Tests/Services/`).

---

## 4. Wybór mikroserwisów dla HolidAI

Propozycja **kontekstów** (do doprecyzowania z product ownerem):

| Serwis            | Bounded Context   | Odpowiedzialność (krótko)                    |
|-------------------|-------------------|----------------------------------------------|
| Identity          | Tożsamość / Auth  | Rejestracja, logowanie, JWT, profile podstawowe |
| Trips             | Wycieczki         | Tworzenie wycieczek, rezerwacje, stan wycieczki |
| Destinations      | Katalog           | Destynacje, miejsca, ceny, dostępność        |
| Recommendations   | Rekomendacje / AI | Propozycje wycieczek (Holid**AI**)          |
| Notifications     | Powiadomienia     | E-mail, push, powiadomienia wewnętrzne       |

Każdy z nich ma **własną bazę**; współpraca przez HTTP (synchronicznie) lub kolejki/eventy (asynchronicznie). Transakcje obejmujące wiele serwisów wymagają **Saga** lub eventów i **eventual consistency** (opis w eBooku Microsoft i u Newmana).

---

## 5. Komunikacja między serwisami

- **Synchroniczna (HTTP/gRPC):** gdy klient potrzebuje natychmiastowej odpowiedzi (np. „pobierz szczegóły wycieczki”). Ryzyko: coupling i awarie kaskadowe – stosować ostrożnie, z timeoutami i Polly.
- **Asynchroniczna (kolejki, eventy):** gdy można zaakceptować opóźnienie (np. „wycieczka utworzona” → Notifications wysyła maila). Zgodne z „smart endpoints, dumb pipes” i eShopOnContainers (EventBus, RabbitMQ/Azure Service Bus).

**Źródła:** Sam Newman „Building Microservices” (rozdziały o komunikacji), Microsoft – „Communication in a microservice architecture”.

---

## 6. Podsumowanie zasad (do nauki)

1. **Jeden Bounded Context → jeden (lub kilka) mikroserwisów** – granice z DDD, nie „warstwy techniczne”.
2. **Database per service** – każdy serwis ma własną bazę; brak bezpośredniego dostępu innych serwisów do tej bazy.
3. **Zależności do środka** – Domain bez zewnętrznych zależności; API i Infrastructure zależą od Application/Domain.
4. **Brama API** – jeden punkt wejścia dla klientów; routowanie i często auth.
5. **Building Blocks** – tylko wspólna infrastruktura (eventy, health, logowanie); bez logiki domenowej.
6. **Design for failure** – retry, circuit breaker, eventual consistency przy operacjach rozproszonych.

---

## 7. Źródła do dalszej lektury

- **Microsoft:** [.NET Microservices: Architecture for Containerized .NET Applications](https://learn.microsoft.com/en-us/dotnet/architecture/microservices/) (eBook + PDF).
- **eShopOnContainers:** [GitHub](https://github.com/dotnet-architecture/eShopOnContainers) – referencyjna struktura i implementacja.
- **Martin Fowler:** [Microservices Guide](https://martinfowler.com/microservices/), [BoundedContext](https://martinfowler.com/bliki/BoundedContext.html).
- **Sam Newman:** „Building Microservices”, 2nd ed. – modelowanie serwisów, komunikacja, migracja z monolitów.
- **Chris Richardson (microservices.io):** [Database per service](https://microservices.io/patterns/data/database-per-service.html), [API Gateway](https://microservices.io/patterns/apigateway.html).

Szkielet w tym repozytorium realizuje powyższe zasady i służy jako baza do nauki i rozwoju HolidAI.
