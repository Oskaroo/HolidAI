Masz dobry kierunek, ale w obecnym podejściu widzę jeden główny błąd: za wcześnie poszedłeś w “mam kilka mikroserwisów”, zanim zbudowałeś dojrzałe fundamenty operacyjne. To jest bardzo częsty antywzorzec edukacyjny. Ludzie rozbijają system na serwisy, mają REST i CRUD-y, a potem okazuje się, że:
	•	nie mają sensownego podziału domeny,
	•	nie mają obserwowalności,
	•	nie mają asynchronicznej komunikacji,
	•	nie mają odporności na awarie,
	•	nie mają deploymentu, secretsów, health checków, retry, tracingu,
	•	i finalnie uczą się głównie “networkingu między CRUD-ami”, a nie architektury systemów.

To nie znaczy, że zrobiłeś źle. To znaczy, że teraz powinieneś przestawić projekt z “wiele API” na “mały, ale operacyjnie dojrzały system rozproszony”.

Dla .NET bardzo sensowną ścieżką na start jest dołożenie .NET Aspire do lokalnej orkiestracji i developmentu rozproszonej aplikacji, bo daje spójne uruchamianie usług, service discovery i observability pod lokalny development. To nie zastępuje Kubernetes, ale świetnie porządkuje etap przejściowy.  ￼

Mój werdykt o architekturze na dziś

Co zostawiłbym:
	•	.NET jako backend
	•	PostgreSQL jako główną bazę transakcyjną
	•	REST na początku
	•	prywatny projekt domenowy, który znasz i chcesz rozwijać miesiącami

Co bym zmienił:
	1.	Nie dodawaj od razu kolejnych mikroserwisów tylko dlatego, że “mikroserwisy”.
Najpierw sprawdź, czy obecne serwisy mają realne granice biznesowe i własność danych.
	2.	Przestań myśleć o CRUD jako o funkcjach systemu.
System ofert wakacyjnych to nie CRUD system. To bardziej:
	•	ingest ofert,
	•	normalizacja danych,
	•	wyszukiwanie,
	•	ranking,
	•	rekomendacje,
	•	powiadomienia,
	•	personalizacja,
	•	analityka,
	•	monitoring jakości danych.
	3.	Event-driven architecture wdrażaj dopiero wtedy, gdy masz konkretne zdarzenia domenowe.
Nie publikuj eventów typu HotelUpdated tylko dlatego, że wypada. Publikuj, kiedy event niesie sens biznesowy, np.:
	•	OfferImported
	•	OfferPriceChanged
	•	OfferExpired
	•	SearchPerformed
	•	PriceAlertTriggered
	•	RecommendationGenerated
	4.	Nie bierz K8s za wcześnie jako głównego celu.
Kubernetes bez sensownego CI/CD, health checks, metrics, logs i gotowych kontenerów uczy głównie YAML-i.
Najpierw konteneryzacja, obserwowalność i deployment discipline, potem K8s. Kubernetes jest platformą uruchomieniową, nie substytutem architektury. Oficjalna dokumentacja podkreśla, że K8s służy do automatyzacji wdrażania, skalowania i zarządzania skonteneryzowanymi aplikacjami, a środowisko produkcyjne wymaga planowania odporności i operacyjności.  ￼

⸻

Roadmapa 9–12 miesięcy pod Twój projekt

Założenie: masz 1–2h dziennie, więc plan musi być selektywny, nie “wszystko naraz”.
Najlepszy model to 4 etapy:
	1.	Fundamenty rozproszonego systemu
	2.	Event-driven + search + data flow
	3.	Kubernetes + operacyjność
	4.	AI features + ranking + rekomendacje

Etap 1 — miesiące 1–3

Cel: z prywatnego “multi-API CRUD” zrobić sensowny system rozproszony

Kolejność technologii i koncepcji
	1.	Docker
	2.	lokalna orkiestracja usług
	3.	service discovery / konfiguracja środowisk
	4.	health checks, retries, timeouts, circuit breaker
	5.	observability: logs, traces, metrics
	6.	API gateway / edge entry
	7.	auth między usługami i na zewnątrz

Co dodać do projektu krok po kroku

Krok 1: uporządkuj bounded contexts

Zamiast “kilka serwisów”, zrób 4–6 sensownych domen:
	•	Catalog Service – oferta, hotel, lokalizacja, terminy, podstawowe dane
	•	Search Service – query, filtrowanie, sortowanie, indeks
	•	Pricing Service – cena końcowa, promocje, waluta, historia zmian cen
	•	Availability Service – dostępność ofert / terminów
	•	User Service – profile, preferencje, alerty
	•	Notification Service – alerty cenowe, maile/push

Jeśli masz dziś więcej, prawdopodobnie część można połączyć.
Na Twoim etapie mniej serwisów, ale lepiej zrobionych jest bardziej edukacyjne niż 12 cienkich mikroserwisów.

Krok 2: dodaj Docker do wszystkiego

Skonteneryzuj:
	•	każdy serwis .NET
	•	PostgreSQL
	•	broker, którego dodasz później
	•	observability stack

Naucz się:
	•	multi-stage Dockerfile
	•	env vars i secrets
	•	sieci kontenerowych
	•	docker compose jako lokalne środowisko

Krok 3: dodaj lokalną orkiestrację i observability

Tu masz dwie sensowne drogi:
	•	Docker Compose + własna konfiguracja
	•	albo .NET Aspire do developmentu lokalnego

Dla nauki i przy .NET wybrałbym:
najpierw Aspire lub Compose, ale z naciskiem na telemetrię.

OpenTelemetry w .NET wspiera generowanie i eksport telemetryki dla traces, metrics i logs, a logi integrują się z ILogger.  ￼

Dodaj:
	•	correlation id
	•	distributed tracing
	•	request metrics
	•	structured logging
	•	dashboard z trace’ami i metrykami

Krok 4: resilience

Każdy sync call między serwisami:
	•	timeout
	•	retry z backoff
	•	circuit breaker
	•	idempotencja tam, gdzie potrzebna

To jest ważniejsze niż kolejny framework.

Krok 5: edge layer

Dodaj jedno wejście do systemu:
	•	API Gateway / BFF później pod frontend
	•	rate limiting
	•	request logging
	•	auth entry point

Krok 6: auth

Na tym etapie nie rób od razu skomplikowanego IAM.
Wystarczy:
	•	JWT dla użytkownika
	•	role lub claims
	•	prosty machine-to-machine auth między usługami albo minimum zaufanego środowiska lokalnego

Efekt po 3 miesiącach

Masz system, który:
	•	da się uruchomić jednym poleceniem,
	•	ma sensowne granice domenowe,
	•	ma telemetrię,
	•	ma odporność na podstawowe awarie,
	•	ma edge point,
	•	i dopiero od tego momentu zaczyna przypominać coś realnego.

⸻

Etap 2 — miesiące 4–6

Cel: przejście z “REST CRUD” do przepływów domenowych i search platformy

Kolejność technologii i koncepcji
	1.	broker wiadomości
	2.	event-driven architecture
	3.	outbox pattern
	4.	eventual consistency
	5.	read models
	6.	search index
	7.	cache

Co dodać krok po kroku

Krok 1: broker wiadomości

Dla nauki produkcyjnej masz trzy rozsądne opcje:
	•	RabbitMQ — prostszy start, lokalnie
	•	Azure Service Bus — jeśli chcesz uczyć się Azure (naturalna ścieżka)
	•	Kafka — lepsza nauka event streamingowa, ale cięższa

Optymalnie pod naukę:
najpierw RabbitMQ lokalnie, potem Azure Service Bus gdy idziesz w chmurę.

Bo przy 1–2h dziennie Kafka za wcześnie może Cię zabić operacyjnie i odciągnąć od architektury domenowej.

Krok 2: wprowadź prawdziwe eventy

Nie przerabiaj całego systemu naraz. Zrób 2–3 przepływy:

Przepływ A: import ofert
	•	Import Service pobiera dane z zewnętrznych źródeł
	•	zapisuje do bazy
	•	publikuje OfferImported
	•	Search Service aktualizuje indeks
	•	Notification Service sprawdza alerty
	•	Analytics Service zapisuje zdarzenie

Przepływ B: zmiana ceny
	•	Pricing Service wykrywa zmianę
	•	publikuje OfferPriceChanged
	•	Search aktualizuje indeks
	•	Notification uruchamia alerty cenowe
	•	Recommendation Service aktualizuje scoring

Przepływ C: wyszukiwanie użytkownika
	•	Search Service obsługuje query
	•	publikuje SearchPerformed
	•	Analytics zapisuje event
	•	Recommendation Service uczy się preferencji

Krok 3: outbox pattern

To jest obowiązkowe.
Jeśli zapisujesz dane i publikujesz event bez outboxa, uczysz się błędnego wzorca.

Krok 4: read models

Nie każ wszystkiego czytać z jednego modelu transakcyjnego.
Dodaj:
	•	read model pod listę ofert
	•	read model pod szczegóły oferty
	•	read model pod alerty cenowe użytkownika

Krok 5: search engine

Tu nie pakowałbym od razu full-blown Elasticsearch/OpenSearch, chyba że bardzo chcesz.
Masz dwie rozsądne ścieżki:

Ścieżka A — prostsza i bardziej spójna na start
	•	PostgreSQL + full text search
	•	osobne tabele read model
	•	potem dopiero OpenSearch

Ścieżka B — bardziej “production-like” dla wyszukiwarki
	•	OpenSearch/Elasticsearch jako search layer

Mój krytyczny komentarz:
dla projektu 1–2h dziennie od razu osobny search engine może być za wcześnie, jeśli nie masz jeszcze event flow i observability.
Najpierw:
	•	query model,
	•	asynchroniczne odświeżanie read modeli,
	•	sensowne filtry i sortowanie,
	•	dopiero potem dedykowany indeks.

Krok 6: cache

Dodaj Redis do:
	•	cache wyników searcha
	•	cache szczegółów popularnych ofert
	•	rate limiting / sesje / krótkie dane pomocnicze

Efekt po 6 miesiącach

Masz system, który uczy Cię:
	•	async workflows,
	•	eventual consistency,
	•	odseparowania write i read modelu,
	•	realnych problemów integracyjnych,
	•	podstaw nowoczesnej platformy searchowej.

⸻

Etap 3 — miesiące 7–9

Cel: wejście w Kubernetes w dobrym momencie

Kolejność technologii i koncepcji
	1.	Kubernetes local cluster
	2.	Deployments, Services, ConfigMaps, Secrets
	3.	Ingress
	4.	HPA
	5.	probes
	6.	stateful workloads
	7.	Helm
	8.	CI/CD deployment

Kubernetes rozróżnia typowe workloady stateless przez Deployment, a aplikacje stanowe z trwałą tożsamością i storage przez StatefulSet. Ingress jest warstwą wystawiania ruchu HTTP(S) do usług.  ￼

Co dodać krok po kroku

Krok 1: local K8s

Uruchom lokalnie jeden klaster:
	•	k3d albo kind albo minikube

Nie bierz od razu AKS.
Najpierw zrozum obiekty K8s lokalnie.

Krok 2: wdrożenie 2–3 usług, nie całego świata

Na start wrzuć:
	•	Catalog Service
	•	Search Service
	•	PostgreSQL poza klastrem albo jako osobny lokalny komponent
	•	Redis
	•	broker

Krok 3: naucz się tych obiektów naprawdę
	•	Deployment
	•	Service
	•	ConfigMap
	•	Secret
	•	Ingress
	•	HPA
	•	liveness/readiness probes
	•	resource requests/limits

Krok 4: obserwowalność w K8s

Twoje traces, metrics i logs muszą działać również po migracji do K8s.
Inaczej K8s będzie dla Ciebie tylko “gdzie coś wrzuciłem”.

Krok 5: Helm

Jak już ręcznie zrozumiesz manifesty, dopiero Helm.
Nie wcześniej.

Krok 6: CI/CD

Dodaj pipeline:
	•	build
	•	test
	•	container image
	•	security scan podstawowy
	•	deploy na lokalny/dev cluster

Krok 7: chaos i awarie

Zasymuluj:
	•	pad brokera
	•	pad jednego serwisu
	•	wolną bazę
	•	restart poda
	•	brak readiness

Właśnie wtedy zaczynasz rozumieć, po co jest K8s.

Efekt po 9 miesiącach

Nie tylko “umiesz Kubernetes”, ale:
	•	rozumiesz deployment aplikacji rozproszonej,
	•	wiesz co jest stateless, a co stateful,
	•	umiesz wystawić ingress,
	•	znasz probes, scaling i rollouty,
	•	i widzisz telemetrykę po wdrożeniu.

⸻

Etap 4 — miesiące 10–12

Cel: AI i bardziej zaawansowane feature’y, ale osadzone w istniejącym systemie

Tu też trzeba być krytycznym:
większość projektów “AI” dokleja chat okienko bez sensu domenowego.
W Twoim systemie wakacyjnym AI ma sens tylko wtedy, gdy wspiera realny use case.

Najlepsze feature’y AI do tego projektu

1. Semantic search ofert

Użytkownik wpisuje:
	•	„spokojne miejsce dla par bez dzieci”
	•	„budżetowo, ciepło zimą, krótki lot”
	•	„hotel z dobrym jedzeniem i plażą blisko”

To jest bardzo dobry use case pod embeddings + vector search.

Jeśli chcesz zostać przy PostgreSQL, rozsądnym krokiem jest pgvector. To rozszerzenie PostgreSQL do vector similarity search; wspiera exact i approximate nearest neighbor search oraz różne metryki odległości. Niedawno ukazała się wersja 0.8.2.  ￼

2. RAG nad opisami ofert i FAQ

Możesz zbudować:
	•	“zapytaj o tę ofertę”
	•	“podsumuj plusy/minusy”
	•	“czy ta oferta pasuje dla rodziny z dzieckiem?”

Ale uwaga: najpierw zrób retrieval pipeline, dopiero potem LLM.

3. Recommendation engine

Na początek bez wielkiej ML magii:
	•	scoring rule-based
	•	potem embeddings/preference profile
	•	potem hybrydowy ranking

4. AI enrichment pipeline

Osobny proces:
	•	czyści opisy ofert,
	•	ekstrahuje cechy,
	•	taguje ofertę:
	•	family-friendly
	•	nightlife
	•	beach-nearby
	•	quiet
	•	premium
	•	remote-work-friendly

To jest świetne, bo uczy Cię:
	•	background jobs,
	•	async pipeline,
	•	model inference jako osobny komponent,
	•	wersjonowania wyników AI.

5. Natural language filters

Konwersja pytania użytkownika na strukturalny filtr:
	•	budżet
	•	region
	•	termin
	•	typ wyjazdu
	•	udogodnienia

To jest lepsze edukacyjnie niż zwykły chatbot.

⸻

Optymalna kolejność nauki technologii i koncepcji

Gdybym miał Ci to ułożyć brutalnie pragmatycznie, kolejność byłaby taka:
	1.	Docker
	2.	Observability: OpenTelemetry, structured logs, traces, metrics  ￼
	3.	Resilience patterns: retry, timeout, circuit breaker
	4.	Lepszy podział domeny i ownership danych
	5.	Broker + event-driven
	6.	Outbox + eventual consistency
	7.	Read models + cache
	8.	Search
	9.	Kubernetes basics
	10.	CI/CD + Helm + scaling
	11.	Vector search / AI enrichment
	12.	LLM / RAG / recommendations

Czyli:
nie AI przed observability
nie Kubernetes przed konteneryzacją i telemetrią
nie Kafka/K8s tylko po to, żeby “mieć w projekcie”

⸻

Konkretna ścieżka rozwoju projektu krok po kroku

Poniżej wersja bardzo praktyczna.

Sprint 1–2
	•	uporządkuj granice serwisów
	•	zrób diagram domeny i przepływów
	•	ustal ownership bazy na serwis
	•	usuń zbędne sync połączenia

Sprint 3–4
	•	dockerize wszystkie serwisy
	•	docker compose
	•	wspólne uruchamianie całości
	•	health checks

Sprint 5–6
	•	OpenTelemetry
	•	centralne logowanie
	•	traces między REST callami
	•	dashboard obserwowalności

Sprint 7–8
	•	timeout/retry/circuit breaker
	•	correlation id
	•	problem details i spójny error handling
	•	rate limiting na wejściu

Sprint 9–10
	•	broker wiadomości
	•	pierwszy event-driven flow: OfferImported
	•	outbox
	•	consumer z retry i DLQ

Sprint 11–12
	•	OfferPriceChanged
	•	alerty cenowe
	•	Notification Service
	•	prosty analytics stream

Sprint 13–14
	•	read model dla wyszukiwania
	•	Redis cache
	•	query optimization
	•	sortowanie i facety

Sprint 15–16
	•	search engine albo zaawansowany PostgreSQL FTS
	•	ranking ofert
	•	historia zmian cen
	•	top destinations / trending

Sprint 17–18
	•	k3d/kind/minikube
	•	Deployments, Services, Ingress
	•	secrets/config
	•	probes

Sprint 19–20
	•	HPA
	•	resource limits
	•	rollout/rollback
	•	Helm

Sprint 21–22
	•	CI/CD build-test-image-deploy
	•	smoke tests
	•	environment separation: local/dev

Sprint 23–24
	•	pgvector
	•	semantic search
	•	AI tagging pipeline
	•	recommendation scoring

⸻

Na co uważać przy projektowaniu mikroserwisów

1. Shared database

Największy klasyk porażki.
Jeśli dwa serwisy piszą do tych samych tabel, to nie masz mikroserwisów, tylko rozproszony monolit.

2. Za dużo synchronicznych zależności

Jeśli jedno kliknięcie musi przejść przez 5 REST calli, system będzie kruchy i trudny do debugowania.

Zasada:
	•	sync do query, gdy trzeba odpowiedzieć od razu
	•	async do workflow i integracji

3. Za małe serwisy

“HotelService”, “CityService”, “CountryService”, “FlightService”, “MealTypeService” jako osobne byty to zwykle absurd edukacyjny.
Granice mają wynikać z domeny i odpowiedzialności, nie z encji.

4. Event spam

Nie wszystko musi być eventem.
Event ma mieć znaczenie biznesowe albo integracyjne.

5. Brak idempotencji

Consumer, który nie radzi sobie z powtórnym eventem, jest źle zaprojektowany.

6. Brak wersjonowania kontraktów

Zarówno REST, jak i eventy powinny mieć strategię ewolucji.

7. Brak ownership danych

Każdy serwis powinien mieć jasno określone:
	•	co zapisuje,
	•	co publikuje,
	•	co czyta lokalnie,
	•	co czyta z read modeli,
	•	czego nie dotyka.

8. Mylenie “cloud-native” z “dużo narzędzi”

Dodanie Kafka, K8s, Redis, Elastic, AI i GraphQL w 2 miesiące nie robi z projektu systemu produkcyjnego.
Robi z niego trudny do utrzymania plac zabaw.

⸻

Jakie funkcjonalności najlepiej dodawać, żeby nauczyć się Kubernetes i AI praktycznie

Pod Kubernetes

Najlepsze feature’y to takie, które wymuszają realne operacyjne decyzje:

1. Importer ofert jako job / cron
	•	cykliczne pobieranie danych
	•	retry
	•	idempotencja
	•	skalowanie workersów

2. Search API z autoskalowaniem
	•	większe obciążenie od reszty
	•	HPA
	•	cache
	•	ingress

3. Notification workers
	•	background consumers
	•	różne kolejki
	•	obsługa spike’ów

4. AI enrichment worker
	•	osobna usługa przetwarzania opisów ofert
	•	cięższe CPU/RAM
	•	async pipeline
	•	dobra nauka resource requests/limits

5. Recommendation service
	•	read-heavy
	•	eksperymenty rankingowe
	•	wersjonowanie modeli/skorów

Pod AI

Najbardziej sensowne i edukacyjne:

1. Semantyczne wyszukiwanie

Największa wartość do nauki i demo.

2. AI tagging ofert

Bardzo praktyczne, bo poprawia klasyczne search/filter.

3. Price alert explanation

Na przykład: “ta oferta jest atrakcyjna, bo cena spadła o X% względem mediany z ostatnich Y dni”.

Tu nie musisz od razu używać LLM.
Najpierw logiczna analityka, potem generacja języka.

4. Personalizacja rankingów

Na podstawie:
	•	historii wyszukiwań,
	•	kliknięć,
	•	ulubionych,
	•	alertów,
	•	zachowań użytkownika.

5. RAG dla opisu oferty

Dobre, ale dopiero po semantic search i AI tagging.

⸻

Mój rekomendowany “minimal optimal stack” dla Twojego projektu

Nie “najwięcej technologii”, tylko najlepszy stosunek nauki do kosztu:

Core
	•	.NET APIs
	•	PostgreSQL
	•	Docker / Docker Compose
	•	OpenTelemetry
	•	Redis
	•	RabbitMQ
	•	lokalnie Aspire albo Compose

Search
	•	najpierw PostgreSQL FTS / read models
	•	potem OpenSearch albo
	•	pgvector pod semantic search  ￼

Platform
	•	k3d/kind/minikube (lokalnie)
	•	Azure: App Service, Key Vault, ACR, AKS (gdy gotowy na chmurę)
	•	Helm
	•	GitHub Actions / Azure DevOps
	•	Ingress + HPA + probes

AI
	•	embeddings
	•	pgvector
	•	background enrichment pipeline
	•	potem LLM/RAG

⸻

Najlepsza strategia nauki przy 1–2h dziennie

Nie ucz się “technologii”.
Ucz się przez kolejne problemy architektoniczne:
	1.	Jak uruchomić cały system spójnie?
	2.	Jak go obserwować?
	3.	Jak go uczynić odpornym?
	4.	Jak unikać ciasnego sprzężenia?
	5.	Jak budować read path i write path osobno?
	6.	Jak wdrożyć i skalować?
	7.	Jak dodać AI tak, żeby miało sens domenowy?

To podejście jest lepsze niż lista “naucz Docker, K8s, Kafka, AI”.

⸻

⸻

Roadmapa nauki Azure

**Cel:** Wprowadzić i nauczyć się Azure w kontekście HolidAI.

Kolejność sensowna dla projektu:

1. **Azure podstawy (przed Etapem 3)**
   - Azure Portal, subskrypcja, resource groups
   - Azure CLI / PowerShell
   - Key Vault (secrets zamiast user-secrets w produkcji)
   - Azure Container Registry (ACR) – obrazy Docker

2. **Azure jako hosting (Etap 1–2)**
   - Azure App Service – prosty deploy .NET API
   - Azure Database for PostgreSQL – managed DB
   - Application Insights – telemetria, traces, metryki (zamiast własnego stacka)

3. **Azure w Etapie 2 (event-driven)**
   - Azure Service Bus – zamiast RabbitMQ, naturalna ścieżka jeśli idziesz w Azure
   - Event Grid – dla event-driven workflows

4. **Azure w Etapie 3 (Kubernetes)**
   - AKS (Azure Kubernetes Service) – po opanowaniu K8s lokalnie
   - Azure DevOps lub GitHub Actions → ACR → AKS

5. **Azure + AI (Etap 4)**
   - Azure OpenAI Service – embeddings, RAG, LLM
   - Cognitive Search – semantic search, jeśli nie pgvector

**Strategia:** Nie zamieniaj wszystkiego na Azure od razu. Najpierw Docker + observability lokalnie, potem jeden serwis na App Service, potem Key Vault, potem Service Bus. Ucz się przez konkretne problemy.

⸻

Kierunek na teraz (stan po walidacji, JWT, Gateway)

**Co masz:**
- Identity + Offers + Gateway (YARP)
- JWT auth, walidacja FluentValidation
- PostgreSQL, user-secrets

**Następne kroki (w kolejności):**

1. **Docker** – skonteneryzuj Identity, Offers, Notifications, Gateway, PostgreSQL; docker-compose do lokalnego uruchomienia
2. **Health checks** – endpoint `/health` w każdym API, sprawdzanie DB
3. **OpenTelemetry** – traces, metryki, correlation id między serwisami
4. **Resilience** – timeout, retry, circuit breaker przy wywołaniach między serwisami
5. **Azure (start)** – Key Vault dla secretów, App Service dla jednego API (np. Identity) jako pierwszy krok w chmurze

⸻

Gdybym miał Ci dać jedną konkretną rekomendację startową na najbliższe 6 tygodni

Zrób dokładnie to:
	1.	uporządkuj bounded contexts,
	2.	dockerize cały system,
	3.	dodaj OpenTelemetry end-to-end,
	4.	dodaj correlation id i resilience,
	5.	uruchom wszystko lokalnie jednym poleceniem,
	6.	dopiero potem dołóż RabbitMQ i pierwszy async flow OfferImported.

To będzie dużo lepsze niż natychmiastowe dokładanie Kubernetes albo AI.

Jeżeli chcesz, mogę Ci teraz rozpisać bardzo konkretny plan miesiąc po miesiącu dla Twojego projektu wakacyjnego, z przykładową strukturą serwisów, eventów i backlogiem feature’ów.