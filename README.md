# OuderConnect - AI.NET Challenge 2

OuderConnect is een transactionele Teams-chatbot waarmee **ouders** hun ouderprofiel, hun kinderen en afspraken kunnen beheren, en waarmee **leerkrachten** hun gegevens, afspraken en vrije tijdsloten voor het oudercontact kunnen opvragen en beheren. Ouders kunnen ook alle vakken en de leerkrachten per vak opzoeken. De bot begrijpt natuurlijke taal (Nederlands), roept de juiste tools aan op de backend-API en antwoordt met gewone tekst of met een Adaptive Card.

Gemaakt door **Kobe Vervoort** voor het vak AI.NET (Thomas More Hogeschool, Geel).

## Oplossingen en architectuur

Het project bestaat uit twee oplossingen in deze repository en een derde oplossing die door de leerkracht gehost wordt:

1. **API-solution (`OuderConnect/`)** - .NET 10 WebAPI volgens dezelfde gelaagde structuur als ChronoSyncAPI, met vier projecten:
   - `Domain`: domeinentiteiten (`Ouder`, `Kind`, `Vak`, `Leerkracht`, `Afspraak`) en hun relaties.
   - `Application`: CQRS-queries en -commands met MediatR, DTO's, FluentValidation-validatoren, AutoMapper-profiel, repository- en Unit of Work-interfaces en uitzonderingen.
   - `Infrastructure`: EF Core `OuderConnectContext`, entiteitsconfiguraties, repositories (met generieke basisrepository), Unit of Work, seed-data voor vakken en leerkrachten en SQLite-registratie.
   - `WebAPI`: `Program` (minimal hosting), controllers die via `IMediator` communiceren, middleware, Swagger en configuratie.
2. **Bot-solution (`OuderConnectBot/`)** - .NET 10 chatbot-API in twee lagen:
   - `OuderConnectBot.API`: `POST /api/chat`, `ChatController`, 5 Adaptive Card builders en getypeerde response-DTO's.
   - `OuderConnectBot.Core`: `DependencyInjection`, de AI-agent (Microsoft Agents AI + OpenAI), `AgentChatService`, tools en modellen.
3. **AzureBot-solution** - de EchoBot van de leerkracht die op Azure gehost wordt. Deze oplossing zit **niet** in deze repository. De AzureBot stuurt berichten door naar `POST /api/chat` van de Bot API (lokaal bereikbaar via Ngrok).

### Database (5 tabellen, 1-op-veel)

```
Vak (1) ──< Leerkracht (1) ──< Afspraak >── (1) Kind >── (1) Ouder
```

| Entiteit    | Velden |
|-------------|--------|
| `Ouder`     | `Id`, `Naam`, `Email` (uniek), `TelefoonNummer`, `Voorkeur` (`Fysiek` of `Online`) |
| `Kind`      | `Id`, `Naam`, `Klas`, `OuderId` |
| `Vak`       | `Id`, `Naam` (uniek) |
| `Leerkracht`| `Id`, `Naam`, `Email` (uniek), `VakId`, `Klas`, `IsKlastitularis`, `Lokaal`, `FotoUrl`, `TeamsUrl` |
| `Afspraak`  | `Id`, `KindId`, `LeerkrachtId`, `Onderwerp`, `DatumTijd`, `Modus` (`Fysiek` of `Online`), `Locatie` |

Een **`Afspraak`** is een gesprek tussen een ouder (via zijn/haar kind) en een leerkracht. Daarom koppelt `Afspraak` zowel aan `Kind` (dat naar de ouder verwijst) als aan `Leerkracht`. Die leerkracht geeft op zijn beurt les in één `Vak`.

De SQLite-database (`ouderconnect.db`) wordt bij de eerste start automatisch aangemaakt met `EnsureCreated()`. De acht vakken en acht leerkrachten worden via EF Core seed-data (`HasData`) aangemaakt.

> **Let op:** als je al een oudere `ouderconnect.db` had van voor de uitbreiding met `Vak`, `Leerkracht` en `Kinderen`, verwijder die eerst (of gebruik `docker compose down -v` voor het Docker-volume). De database wordt dan opnieuw aangemaakt met het juiste schema.

## Waarom een `LeerkrachtDTO` en een `VakDTO`?

De chatbot is er voor twee doelgroepen: ouders en leerkrachten. Daarom is `Leerkracht` een volwaardige entiteit in `Domain` geworden, met een `LeerkrachtDTO` en CQRS-queries in `Application`, een repository in `Infrastructure` en endpoints in `WebAPI`. De vroegere demo-catalogus in de bot is verwijderd; de bot haalt leerkrachten nu via de API op, zodat er één bron van waarheid is.

Ook `Vak` is een volwaardige entiteit met een `VakDTO` en endpoints:

- een leerkracht geeft les in een vak (`Leerkracht.VakId` → `Vak`);
- een afspraak is met een leerkracht van een bepaald vak (`AfspraakDTO` bevat `vakId` en `vakNaam`);
- een ouder kan alle vakken bekijken en de leerkrachten per vak opvragen (`/api/vakken` en `/api/leerkrachten?vakId=...`);
- de bot kan zo de juiste leerkracht voor een vak voorstellen en boeken.

Resultaten (punten) van een kind per vak zijn geen onderdeel van de opdracht en zitten niet in het datamodel. Het vak zelf is wel aanwezig als entiteit, zodat leerkracht en afspraak ernaar verwijzen.

## API-endpoints

Basis-URL lokaal: `http://localhost:5000`

| Methode | Endpoint | Omschrijving |
|---------|----------|--------------|
| `GET`    | `/health` | Health check |
| `GET`    | `/api/ouders` | Alle ouders |
| `GET`    | `/api/ouders/{id}` | Eén ouder |
| `GET`    | `/api/ouders/by-email?email=...` | Ouder opzoeken op e-mailadres |
| `POST`   | `/api/ouders` | Ouder aanmaken |
| `PUT`    | `/api/ouders/{id}` | Ouder aanpassen |
| `DELETE` | `/api/ouders/{id}` | Ouder verwijderen (cascade naar kinderen en afspraken) |
| `GET`    | `/api/kinderen` | Alle kinderen |
| `GET`    | `/api/kinderen/{id}` | Eén kind |
| `GET`    | `/api/kinderen/ouder/{ouderId}` | Kinderen van één ouder |
| `POST`   | `/api/kinderen` | Kind aanmaken |
| `PUT`    | `/api/kinderen/{id}` | Kind aanpassen |
| `DELETE` | `/api/kinderen/{id}` | Kind verwijderen (cascade naar afspraken) |
| `GET`    | `/api/vakken` | Alle vakken |
| `GET`    | `/api/vakken/{id}` | Eén vak |
| `GET`    | `/api/vakken/by-naam?naam=...` | Vak opzoeken op exacte naam |
| `GET`    | `/api/leerkrachten?naam=&vak=&vakId=&klas=` | Leerkrachten (optioneel gefilterd) |
| `GET`    | `/api/leerkrachten/{id}` | Eén leerkracht |
| `GET`    | `/api/leerkrachten/by-email?email=...` | Leerkracht opzoeken op e-mailadres |
| `GET`    | `/api/leerkrachten/by-naam?naam=...` | Leerkracht opzoeken op exacte volledige naam |
| `GET`    | `/api/afspraken` | Alle afspraken |
| `GET`    | `/api/afspraken/{id}` | Eén afspraak |
| `GET`    | `/api/afspraken/kind/{kindId}` | Afspraken van één kind |
| `GET`    | `/api/afspraken/ouder/{ouderId}` | Afspraken van alle kinderen van één ouder |
| `GET`    | `/api/afspraken/leerkracht/{leerkrachtId}` | Afspraken van één leerkracht |
| `POST`   | `/api/afspraken` | Afspraak boeken (**409 Conflict** bij dubbele boeking) |
| `PUT`    | `/api/afspraken/{id}` | Afspraak aanpassen (ook dubbele-boekingcontrole) |
| `DELETE` | `/api/afspraken/{id}` | Afspraak annuleren |

Een afspraak kan zowel met `leerkrachtId` als met de exacte `leerkrachtNaam` worden aangemaakt of aangepast; de API controleert dat de leerkracht bestaat.

**Dubbele boeking voorkomen:** de API weigert (HTTP 409) een nieuwe of aangepaste afspraak wanneer dezelfde ouder op hetzelfde tijdstip al een afspraak heeft (binnen 1 minuut) **of** wanneer dezelfde leerkracht op dat tijdstip al een afspraak heeft. De foutmelding wordt als ProblemDetails teruggegeven en door de bot omgezet in een waarschuwende Adaptive Card.

Foutafhandeling gebeurt centraal via middleware: `400` bij ongeldige invoer (FluentValidation via `ValidationBehaviour`), `404` wanneer iets niet bestaat, `409` bij conflicten.

## Bot: tools en Adaptive Cards

### AI-agent

`OuderConnectBot.Core/DependencyInjection.cs` registreert een `AIAgent` volgens de lesaanpak:

```csharp
var client = new OpenAIClient(apiKey);
IChatClient chatClient = client.GetChatClient(model).AsIChatClient();

AIAgent agent = chatClient.AsAIAgent(
    instructions: instructions,
    name: "OuderConnectAssistant",
    tools: [
        .. ToolExtensions.CreateToolsFrom(ouderTool),
        .. ToolExtensions.CreateToolsFrom(kindTool),
        .. ToolExtensions.CreateToolsFrom(afspraakTool),
        .. ToolExtensions.CreateToolsFrom(leerkrachtTool),
        .. ToolExtensions.CreateToolsFrom(vakTool)
    ]);
```

- **Model:** `gpt-4o-mini` (instelbaar via `OpenAI:Model`).
- **API-sleutel:** uitsluitend de environment variable `OPENAI_API_KEY` (de enige waarde die niet uit `appsettings.json` komt).
- **Sessies:** `AgentChatService` bewaart per `sessionId` een `AgentSession`, zodat de bot gesprekscontext onthoudt.
- **Instructies:** de systeemprompt beschrijft de werkwijze voor zowel ouders als leerkrachten en de exacte JSON-antwoordformaten die de bot gebruikt voor de Adaptive Cards.

### Tools (29, verspreid over 5 toolklassen)

De tools staan in aparte bestanden onder `OuderConnectBot.Core/Tools/` en erven van `OuderConnectToolBase` (die de `HttpClient` met `OuderConnectApi:Url` uit `appsettings.json` en gedeelde helpers bevat):

- `OuderTool.cs` - **Ouders:** `GetAllOudersAsync`, `GetOuderByIdAsync`, `GetOuderByEmailAsync`, `CreateOuderAsync`, `UpdateOuderAsync`, `DeleteOuderAsync`
- `KindTool.cs` - **Kinderen:** `GetAllKinderenAsync`, `GetKinderenByOuderAsync`, `GetKindByIdAsync`, `CreateKindAsync`, `UpdateKindAsync`, `DeleteKindAsync`
- `AfspraakTool.cs` - **Afspraken:** `GetAllAppointmentsAsync`, `GetAppointmentByIdAsync`, `GetAppointmentsByKindAsync`, `GetAppointmentsByOuderAsync`, `GetAppointmentsByLeerkrachtAsync`, `CreateAppointmentAsync` (vereist `kindId` + 5 andere velden), `UpdateAppointmentAsync`, `CancelAppointmentAsync`
- `LeerkrachtTool.cs` - **Leerkrachten en planning:** `SearchLeerkrachtenAsync` (zoekt via de API op naam, vak en klas), `GetLeerkrachtenByVakAsync` (alle leerkrachten van één vak), `GetLeerkrachtByIdAsync`, `GetLeerkrachtByEmailAsync`, `GetLeerkrachtByNaamAsync`, `GetAvailableSlotsAsync` (berekent vrije/bezette blokken van 20 min tussen 16:00 en 20:00 voor een leerkracht op een datum)
- `VakTool.cs` - **Vakken:** `GetAllVakkenAsync`, `GetVakByIdAsync`, `GetVakByNaamAsync`

`ToolExtensions.CreateToolsFrom(instance)` zet via reflectie alle publieke methodes van een toolklasse om naar `AITool`s. In `DependencyInjection.cs` wordt dit rechtstreeks in de `tools`-collectie van `AsAIAgent` gebruikt.

Schrijfacties geven een gestructureerd `ToolResult<T>` terug (`success`, `statusCode`, `data`, `error`), zodat de AI een 409-conflict kan herkennen en correct kan reageren.

### Onderwerpen, tools en mogelijkheden

De chatbot heeft drie **hoofdonderwerpen**: **Ouders**, **Leerkrachten** en **Afspraken**. **Kinderen** en **Vakken** zijn **ondersteunende onderwerpen**: de chatbot start daar geen zelfstandig gesprek over, maar gebruikt ze binnen de ouder-, leerkracht- en afspraakflow. Kinderen horen bij een ouder en vakken helpen om de juiste leerkracht voor een afspraak te vinden.

#### Ouders (hoofdonderwerp)

| Tool | Wat kan de chatbot hiermee? |
|------|-----------------------------|
| `GetAllOudersAsync` | Alle ouderprofielen opvragen. |
| `GetOuderByIdAsync` | Eén ouderprofiel opzoeken op id. |
| `GetOuderByEmailAsync` | Een bestaand ouderprofiel opzoeken op e-mailadres. Dit is het startpunt voor een terugkerende ouder. |
| `CreateOuderAsync` | Een nieuw ouderprofiel aanmaken met naam, e-mail, telefoonnummer en voorkeur (`Fysiek` of `Online`). Geeft de `parent`-kaart terug. |
| `UpdateOuderAsync` | Een bestaand ouderprofiel aanpassen. De bot haalt eerst het huidige profiel op. |
| `DeleteOuderAsync` | Een ouderprofiel verwijderen na expliciete bevestiging. De bot waarschuwt dat de kinderen en afspraken van de ouder ook verwijderd worden. |

#### Leerkrachten (hoofdonderwerp)

| Tool | Wat kan de chatbot hiermee? |
|------|-----------------------------|
| `SearchLeerkrachtenAsync` | Leerkrachten zoeken op (deel van) naam, vak en/of klas. Met lege filters krijgt de bot alle leerkrachten met hun vak. |
| `GetLeerkrachtenByVakAsync` | Alle leerkrachten van één vak opvragen via het vak-id. |
| `GetLeerkrachtByIdAsync` | Eén leerkracht opzoeken op id. |
| `GetLeerkrachtByNaamAsync` | Een leerkracht identificeren op exacte volledige naam, bijvoorbeeld wanneer een leerkracht zich voorstelt. |
| `GetLeerkrachtByEmailAsync` | Een leerkracht identificeren op e-mailadres. |
| `GetAvailableSlotsAsync` | Vrije en bezette tijdsloten opvragen voor een leerkracht op een datum (16:00–20:00 in blokken van 20 minuten). |

De bot toont naam, e-mail, vak, klas, of de leerkracht klastitularis is, lokaal, foto-URL en Teams-link. Voor een fysiek gesprek stelt de bot het lokaal voor; voor een online gesprek de Teams-link.

#### Afspraken (hoofdonderwerp)

| Tool | Wat kan de chatbot hiermee? |
|------|-----------------------------|
| `GetAllAppointmentsAsync` | Alle afspraken opvragen. |
| `GetAppointmentByIdAsync` | Eén afspraak opzoeken op id. |
| `GetAppointmentsByKindAsync` | Alle afspraken van één kind opvragen. |
| `GetAppointmentsByOuderAsync` | Alle afspraken van alle kinderen van één ouder opvragen. |
| `GetAppointmentsByLeerkrachtAsync` | De agenda van één leerkracht opvragen (met kind, klas, ouder, vak, onderwerp, modus en locatie). |
| `CreateAppointmentAsync` | Een afspraak boeken voor een kind bij een leerkracht, met onderwerp, datum/tijd, modus en locatie. Bij succes geeft de bot de `appointment`-kaart terug. |
| `UpdateAppointmentAsync` | Een bestaande afspraak gedeeltelijk aanpassen, bijvoorbeeld verplaatsen of een andere leerkracht/kind kiezen. |
| `CancelAppointmentAsync` | Een afspraak annuleren na expliciete bevestiging. Geeft de `cancelled`-kaart terug; het tijdslot komt opnieuw vrij. |

De API voorkomt dubbele boekingen voor zowel dezelfde ouder als dezelfde leerkracht op hetzelfde tijdstip. Bij een `409 Conflict` toont de bot de `conflict`-kaart en vraagt ze om een ander tijdslot te kiezen.

#### Kinderen (ondersteunend onderwerp)

| Tool | Wat kan de chatbot hiermee? |
|------|-----------------------------|
| `GetAllKinderenAsync` | Alle kinderen opvragen. |
| `GetKinderenByOuderAsync` | De kinderen van één ouder opvragen. |
| `GetKindByIdAsync` | Eén kind opzoeken op id. |
| `CreateKindAsync` | Een kind toevoegen aan een ouder met naam, klas en ouder-id. Geeft de `kind`-kaart terug. |
| `UpdateKindAsync` | Naam, klas of ouder van een bestaand kind aanpassen. |
| `DeleteKindAsync` | Een kind verwijderen na expliciete bevestiging. De bot waarschuwt dat de afspraken van het kind ook verwijderd worden. |

Kinderen worden niet als zelfstandig gespreksonderwerp gebruikt, maar beheerd binnen de ouderflow en gebruikt om een afspraak aan een kind te koppelen.

#### Vakken (ondersteunend onderwerp)

| Tool | Wat kan de chatbot hiermee? |
|------|-----------------------------|
| `GetAllVakkenAsync` | Alle vakken met hun id opvragen. |
| `GetVakByIdAsync` | Eén vak opzoeken op id. |
| `GetVakByNaamAsync` | Eén vak opzoeken op exacte naam, bijvoorbeeld `Wiskunde`. |

Vakken worden niet als zelfstandig gespreksonderwerp gebruikt, maar ondersteunen de leerkracht- en afspraakflow: de bot gebruikt het vak-id of de vaknaam om via `GetLeerkrachtenByVakAsync` of `SearchLeerkrachtenAsync` de juiste leerkracht te vinden om te spreken tijdens een oudercontact.

### Adaptive Cards (5)

De `ChatController` volgt de lesaanpak: hij controleert met `HasKey` welke JSON-sleutel de bot terugstuurde, deserialiseert naar een getypeerde response-DTO en laat de bijhorende card builder de kaart maken. De kaarten bevatten telkens een gehoste afbeelding (Flaticon CDN), een titel, de bevestigingstekst, de gegevens als `FactSet` en een vervolgvraag.

| Kaart | JSON-sleutel | Inhoud |
|-------|--------------|--------|
| `ParentCreatedCardBuilder` | `parent` | Ouderprofiel aangemaakt |
| `KindCreatedCardBuilder` | `kind` | Kind toegevoegd |
| `AppointmentBookedCardBuilder` | `appointment` | Afspraak geboekt met datum, leerkracht, vak, kind, ouder en locatie |
| `AppointmentCancelledCardBuilder` | `cancelled` | Afspraak geannuleerd, tijdslot opnieuw vrij |
| `DoubleBookingCardBuilder` | `conflict` | Dubbele boeking voorkomen + foutmelding |

Alle andere antwoorden (overzichten, leerkrachtoverzichten, vragen, foutmeldingen) worden als gewone tekst teruggegeven.

### Chat-endpoint

```
POST /api/chat
Content-Type: application/json

{ "sessionId": "demo-sessie-1", "message": "Hallo, wie ben je?" }
```

Antwoord:

```json
{ "reply": "..." }
```

`reply` bevat gewone tekst óf de JSON van een Adaptive Card.

## Vereisten

- .NET 10 SDK
- OpenAI API-sleutel
- Optioneel: Ngrok om de Bot API extern bereikbaar te maken voor de AzureBot van de leerkracht
- Optioneel: Docker Desktop

## Lokaal starten

1. Stel de OpenAI-sleutel in als environment variable:
   ```powershell
   $env:OPENAI_API_KEY = "sk-..."
   ```
   Alle andere instellingen staan in `appsettings.json`.
2. Start de WebAPI (poort 5000):
   ```powershell
   dotnet run --project OuderConnect\WebAPI
   ```
   De SQLite-database wordt automatisch aangemaakt in `OuderConnect\WebAPI\data\ouderconnect.db`. Swagger is bereikbaar op `http://localhost:5000/swagger`.
3. Start de Bot API (poort 5001), in een tweede terminal:
   ```powershell
   dotnet run --project OuderConnectBot\OuderConnectBot.API
   ```
   Swagger is beschikbaar op `http://localhost:5001/swagger` in de Development-omgeving.
4. Test de bot via de `.http`-bestanden of met curl:
   ```powershell
   Invoke-RestMethod -Method Post -Uri http://localhost:5001/api/chat `
     -ContentType 'application/json' `
     -Body '{"sessionId":"test-1","message":"Hallo, wie ben je?"}'
   ```
5. Voor Teams: stel de Bot API extern bloot met Ngrok en geef de URL door aan de AzureBot van de leerkracht:
   ```powershell
   ngrok http 5001
   ```

### Builden

```powershell
dotnet build OuderConnect\OuderConnect.slnx
dotnet build OuderConnectBot\OuderConnectBot.slnx
```

### Docker (optioneel)

```powershell
$env:OPENAI_API_KEY = "sk-..."
docker compose up --build
```

- WebAPI: `http://localhost:5000` (database in het volume `ouderconnect-data`), Swagger op `http://localhost:5000/swagger`
- Bot API: `http://localhost:5001`
- De containers gebruiken intern `http://ouderconnect-webapi:5000/api/` als API-URL (ingesteld in `OuderConnectBot.API/appsettings.Production.json`).
- Enkel `OPENAI_API_KEY` wordt als environment variable aan de Bot API-container meegegeven.

## Configuratie

| Instelling | Waar | Standaard |
|------------|------|-----------|
| `OPENAI_API_KEY` | environment variable (enige env var) | verplicht |
| `OpenAI:Model` | `appsettings.json` van Bot API | `gpt-4o-mini` |
| `OuderConnectApi:Url` | `appsettings.json` van Bot API | `http://localhost:5000/api/` |
| `ConnectionStrings:Default` | `appsettings.json` van WebAPI | `Data Source=data/ouderconnect.db` |

## Belangrijke opmerkingen

- De **AzureBot/EchoBot van de leerkracht** is niet opgenomen in deze repository; enkel de Bot API die de berichten van de AzureBot ontvangt.
- De **vakken en leerkrachten** zitten nu in de SQLite-database en worden bij de eerste start geseed. De bot gebruikt daarvoor de gewone API-endpoints en dus geen statische catalogus meer.
- De **afbeeldingen** op de Adaptive Cards worden gehost via de Flaticon CDN en vereisen internettoegang in Teams.
- De **database** wordt niet vooraf meegeleverd; ze wordt bij de eerste start van de WebAPI aangemaakt. Verwijder een oude database als het schema gewijzigd is.
- De API-tests zijn uitgevoerd met de WebAPI en Bot API lokaal; de Teams-integratie zelf hangt af van de AzureBot van de leerkracht.
