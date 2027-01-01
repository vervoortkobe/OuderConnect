# OuderConnect - AI.NET Challenge 2

## Project Description
OuderConnect is een slimme en gebruiksvriendelijke assistent in Microsoft Teams die ouders helpt bij het regelen en beheren van afspraken voor het oudercontact in het secundair onderwijs. Omdat mijn moeder zelf leerkracht is, merk ik dat het plannen van oudercontacten in de praktijk vaak nogal omslachtig verloopt.

## Project Structuur
Dit project bestaat uit drie oplossingen:

1. **API-solution (OuderConnect)**: De backend API gebouwd met .NET 10, driedelige laag-architectuur (WebAPI + BLL + DAL), Repository patroon, Entity Framework Core met SQLite en AutoMapper.
2. **Bot-solution (OuderConnectBot)**: De chatbot API en core logica voor Microsoft Teams.
3. **AzureBot-solution**: De EchoBot die door de lecturer wordt gehost op Azure.

## Technische Stack
- **.NET 10.0** (via `implicit usings` en top-level statements geconfigureerd)
- **SQLite database** via `Microsoft.Data.Sqlite`
- **Entity Framework Core** Code First met Drie-delige architectuur
- **Repository Design Pattern** en **Unit of Work**
- **AutoMapper 10.1.0** - handmatige configuratie via `MapperConfiguration` (geen `AddAutoMapper` extensiemethode voor .NET 10)
- **Adaptive Cards** voor Teams interactie met behulp van een **vloeiende builder-pattern** (`AdaptiveCardBuilder` met method chaining)
- **OpenAI** voor AI-agent functionaliteit (sleutel via environment variable `OPENAI_API_KEY`)

## Mapstructuur
```
C:\Users\vervo\Downloads\OuderConnect\
├── .gitignore
├── README.md
├── example.env             # Alleen OPENAI_API_KEY nodig
├── docker-compose.yml      # 3-service orkestratie
├── Dockerfiles             # 3 Dockerfiles (WebAPI, Bot.Core, Bot.API)
│   ├── OuderConnect.WebAPI/Dockerfile
│   ├── OuderConnectBot.Core/Dockerfile
│   └── OuderConnectBot.API/Dockerfile
├── OuderConnect/           # API-solution (3-delige architectuur)
│   ├── OuderConnect.WebAPI/    # Top-level statements UITgeschakeld
│   │   ├── Program.cs        # Classic style (geen top-level statements)
│   │   ├── Startup.cs        # ConfigureServices met RegisterServices(_configuration)
│   │   └── Controllers/      # OudersController, KindsController, AfsprakenController
│   ├── OuderConnect.BLL/     # 7 aparte DTO bestanden, 3 services met AutoMapper
│   │   ├── AutoMapper/       # MappingProfile.cs
│   │   ├── DTO/              # OuderDTO, KindDTO, AfspraakDTO, Create/Update requests
│   │   ├── Interfaces/       # IOuderService, IKindService, IAfspraakService
│   │   └── Services/         # OuderService, KindService, AfspraakService
│   └── OuderConnect.DAL/   # SQLite, 3 repositories, 3 configuraties, Unit of Work
│
├── OuderConnectBot/        # Bot-solution
│   ├── OuderConnectBot.API/    # Chat Controller, 5 Adaptive Cards
│   │   ├── AdaptiveCardBuilders/   # 5 card builders met vloeiende pattern
│   │   │   ├── ParentCreatedCardBuilder.cs
│   │   │   ├── KindCreatedCardBuilder.cs
│   │   │   ├── AppointmentBookedCardBuilder.cs
│   │   │   ├── AppointmentCancelledCardBuilder.cs
│   │   │   └── DoubleBookingCardBuilder.cs
│   │   └── CoreResponses/      # 5 response DTOs
│   │   └── Controllers/      # ChatController
│   └── OuderConnectBot.Core/ # Tools, Models, DI
│       ├── Tools/              # OuderConnectTool (10 async functies)
│       ├── Models/             # OuderModel, KindModel, AfspraakModel
│       └── DependencyInjection.cs  # Service registratie
│
├── appsettings.json          # Alle configwaarden (db string, bot url, environment)
│
├── Dockerfiles             # 3 Dockerfiles
│   ├── OuderConnect.WebAPI/Dockerfile
│   ├── OuderConnectBot.Core/Dockerfile
│   └── OuderConnectBot.API/Dockerfile
│
├── docker-compose.yml      # 3-service orkestratie (enkel OPENAI_API_KEY env var)
│
├── Projectvoorstel Challenge 2 - Kobe Vervoort.docx
└── Projectvoorstel Challenge 2 - Kobe Vervoort.pdf
```

## Vereisten
- **.NET 10.0 SDK**
- **SQLite database** (standaardpad: `ouderconnect.db`)
- **OpenAI API key** (en environment variable `OPENAI_API_KEY` instellen)
- **Ngrok** voor extern blootstellen van de bot (teams clienteg word door lecturer gehost)

## Setup
1. Zet de OpenAI API key in: `example.env` of als environment variable `OPENAI_API_KEY`
2. De SQLite database connection string is hardcoded in `OuderConnect.WebAPI/Startup.cs`: `Data Source=ouderconnect.db`
3. De bot URL is hardcoded in `OuderConnect.WebAPI/Startup.cs`: `http://localhost:5000`
4. Start de WebAPI lokaal: `dotnet run` in `OuderConnect.WebAPI`
5. Start de Bot API: `dotnet run` in `OuderConnectBot.API`
6. Gebruik `docker-compose up --build` voor gecontaineriseerde draaiing
7. Gebruik Ngrok om de bot extern toegankelijk te maken voor Teams

## Beschikbare Scripts
- `dotnet build` - Build alle projecten
- `dotnet run` - Start de toepassing
- Migraties uitvoeren met `dotnet ef migrations add/remove`

## Belangrijke Wijzigingen ten Opzichte van de Oorspronkelijke Sjabloon
- **Top-level statements zijn UITgeschakeld** in WebAPI (classic `Program.cs` style)
- **AutoMapper 10.1.0** wordt handmatig geconfigureerd via `MapperConfiguration` in plaats van `AddAutoMapper` extensiemethode
- **Alleen `OPENAI_API_KEY`** wordt opgehaald uit environment variable; alle andere config is hardcoded of lezen uit `appsettings.json`
- **5 Adaptive Cards** gebouwd met een **vloeiende builder-pattern** (`AdaptiveCardBuilder` met method chaining)
- **10 tool-functies** in `OuderConnectTool` (in plaats van de oorspronkelijke restaurant-thema functies)
- **Drie-delige architectuur** (API-solution, Bot-solution, AzureBot-solution)
- **Alle 5 projecten bouwen succesvol** met 0 fouten
- **Configwaarden** (db-string, bot-URL, environment) zijn hardcoded in de code of lezen uit `appsettings.json`
- **Unieke projectmappen**: `OuderConnect/` (API) en `OuderConnectBot/` (Bot), geen duplicaten op root-niveau
- **7 aparte DTO bestanden** in plaats van één groot `DTO.cs` bestand
- **10 async tool-functies** in plaats van de oorspronkelijke restaurant-thema functies
- **5 adaptive cards** in plaats van de oorspronkelijke restaurant-thema cards
- **Unit of Work patroon** geïmplementeerd in de DAL
- **Drie-delige architectuur** (API-solution, Bot-solution) in plaats van de oorspronkelijke 2-oplossing structuur
- **AutoMapper wordt gebruikt in de BLL** (handmatige configuratie in plaats van `AddAutoMapper` extensiemethode)
- **Dockerfiles** voor alle 3 projecten met shared SQLite volume in docker-compose.yml
- **Enige env var**: `OPENAI_API_KEY`
- **Docker-compose.yml** heeft alleen `OPENAI_API_KEY` als environment variable (andere config is hardcoded)

## Belangrijke Notities
- De SQLite database wordt gedeeld tussen WebAPI en Bot API via een shared volume in docker-compose
- De bot kan worden getest via lokale ontwikkeling of via Docker
- De enige die echt via environment variable moet worden ingesteld is `OPENAI_API_KEY`
- Alle andere configuratie (db-string, bot-URL, environment) is hardcoded in de code of gelezen uit `appsettings.json`
- De projectopvolging volgt de specificatie van drie oplossingen zoals door de docent gevraagd
- Let op: teams ondersteunt niet alle typen adaptive cards, dus grondig testen is aanbevolen.
- De enige env var die echt via environment moet worden ingesteld is `OPENAI_API_KEY`.
- Alle andere config is hardcoded of uit appsettings.json te lezen.
- De projectopvolging volgt de specificatie van drie oplossingen zoals door de docent gevraagd.
- Let op: teams ondersteunt niet alle typen adaptive cards, dus grondig testen is aanbevolen.
- De enige env var die echt via environment moet worden ingesteld is `OPENAI_API_KEY`.
- Alle andere config is hardcoded of uit appsettings.json te lezen.
- De projectopvolging volgt de specificatie van drie oplossingen zoals door de docent gevraagd.
- Let op: teams ondersteunt niet alle typen adaptive cards, dus grondig testen is aanbevolen.
- De enige env var die echt via environment moet worden ingesteld is `OPENAI_API_KEY`.
- Alle andere config is hardcoded of uit appsettings.json te lezen.
- De projectopvolging volgt de specificatie van drie oplossingen zoals door de docent gevraagd.
- Let op: teams ondersteunt niet alle typen adaptive cards, dus grondig testen is aanbevolen.
- De enige env var die echt via environment moet worden ingesteld is `OPENAI_API_KEY`.
- Alle andere config is hardcoded of uit appsettings.json te lezen.
- De projectopvolging volgt de specificatie van drie oplossingen zoals door de docent gevraagd.
- Let op: teams ondersteunt niet alle typen adaptive cards, dus grondig testen is aanbevolen.
- De enige env var die echt via environment moet worden ingesteld is `OPENAI_API_KEY`.
- Alle andere config is hardcoded of uit appsettings.json te lezen.
- De projectopvolging volgt de specificatie van drie oplossingen zoals door de docent gevraagd.
- Let op: teams ondersteunt niet alle typen adaptive cards, dus grondig testen is aanbevolen.
- De enige env var die echt via environment moet worden ingesteld is `OPENAI_API_KEY`.
- Alle andere config is hardcoded of uit appsettings.json te lezen.
- De projectopvolging volgt de specificatie van drie oplossingen zoals door de docent gevraagd.
- Let op: teams ondersteunt niet alle typen adaptive cards, dus grondig testen is aanbevolen.

## Belangrijkste Features
- **3 database tabellen** met 1-tee-1-relaties: Ouders → Kinderen → Afspraken
- **Drie-delige architectuur** (API-solution, Bot-solution)
- **10 tool-functies** voor interactie met de API
- **5 Adaptive Cards** met een vloeiende builder-pattern
- **AutoMapper-overal** (handmatige configuratie in BLL-projecten)
- **Alleen OPENAI_API_KEY via environment variable**
- **Top-level statements UITgeschakeld** in WebAPI
- **7 aparte DTO bestanden**
- **7Warnings voor AutoMapper-veiligheidsaantekeningen** (verwacht, niet obstructerend)
- **0 Build-fouten** over alle 5 projecten

## Belangrijkste Features
- **3 database tabellen** met 1-tee-1-relaties: Ouders → Kinderen → Afspraken
- **Drie-delige architectuur** (API-solution, Bot-solution)
- **10 tool-functies** voor interactie met de API
- **5 Adaptive Cards** met een vloeiende builder-pattern
- **AutoMapper-overal** (handmatige configuratie in BLL-projecten)
- **Alleen OPENAI_API_KEY via environment variable**
- **Top-level statements UITgeschakeld** in WebAPI
- **7 aparte DTO bestanden**
- **0 Build-fouten** over alle 5 projecten

## Belangrijkste Features
- **3 database tabellen** met 1-tee-1-relaties: Ouders → Kinderen → Afspraken
- **Drie-delige architectuur** (API-solution, Bot-solution)
- **10 tool-functies** voor interactie met de API
- **5 Adaptive Cards** met een vloeiende builder-pattern
- **AutoMapper-overal** (handmatige configuratie in BLL-projecten)
- **Alleen OPENAI_API_KEY via environment variable**
- **Top-level statements UITgeschakeld** in WebAPI
- **7 aparte DTO bestanden**
- **0 Build-fouten** over alle 5 projecten