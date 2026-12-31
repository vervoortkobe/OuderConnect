# OuderConnect - AI.NET Project Challenge 2

## Project Description
OuderConnect is een slimme en gebruiksvriendelijke assistent in Microsoft Teams die ouders helpt bij het regelen en beheren van afspraken voor het oudercontact in het secundair onderwijs.

## Project Structuur
Dit project bestaat uit drie oplossingen:

1. **API-solution (OuderConnect)**: De backend API gebouwd met .NET, laaggedrag, Repository patroon en Entity Framework Core met SQLite.
2. **Bot-solution (OuderConnectBot)**: De chatbot API en core logica voor Microsoft Teams.
3. **AzureBot-solution**: De EchoBot die door de lecturer wordt gehost op Azure.

## Technische Stack
- .NET 10.0
- SQLite database
- Entity Framework Core
- Repository Design Pattern
- Layered Architecture
- AutoMapper (handmatige mapping)
- Adaptive Cards voor Teams interactie
- OpenAI voor AI-agent functionaliteit

## Mapstructuur

```
OuderConnect/
├── OuderConnect.WebAPI/        - Controllers, Startup, Program
├── OuderConnect.BLL/           - Services, Interfaces, DTOs
├── OuderConnect.DAL/           - Context, Repositories, Configurations
├── OuderConnectBot.API/        - Chat Controller, Adaptive Cards
├── OuderConnectBot.Core/       - Tools, Models, DependencyInjection
└── OuderConnectBot.slnx/
```

## Vereisten
- .NET 10.0 SDK
- SQLite database bestandslocatie configuratie
- OpenAI API key voor AI-functies
- Ngrok voor extern blootstellen van de bot (teams clienteg word door lecturer gehost)

## Setup
1. Zet de connection string voor de SQLite database in `appsettings.json`
2. Voeg de OpenAI API key toe aan de config
3. Start de WebAPI lokaal: `dotnet run` in `OuderConnect.WebAPI`
4. Start de Bot API: `dotnet run` in `OuderConnectBot.API`
5. Gebruik Ngrok om de bot extern toegankelijk te maken voor Teams

## Beschikbare Scripts
- `dotnet build` - Build alle projecten
- `dotnet run` - Start de toepassing
- Migraties uitvoeren met `dotnet ef migrations add/remove`