FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy Bot.API project files
COPY .\OuderConnectBot.API\OuderConnectBot.API.csproj ./
# Copy Bot.Core project files (needed for AutoMapper, tools, etc.)
COPY .\OuderConnectBot.Core\OuderConnectBot.Core.csproj ./OuderConnectBot.Core/

# Restore dependencies
RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR .\OuderConnectBot.API
RUN dotnet build -c Release -o /app/build

# Publish
FROM build AS publish
RUN dotnet publish -c Release -o /app/publish /p:PublishFocusOnAnalyzers=false

# Final stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app/publish .

# Set environment variables
ENV ASPNETCORE_ENVIRONMENT=Production
ENV OUDERCONNECT_DB_CONNECTION_STRING=Data Source=/app/data/ouderconnect.db
ENV OPENAI_API_KEY=sk-your-openai-api-key-here

# Create data directory
RUN mkdir -p /app/data

EXPOSE 80
ENTRYPOINT ["dotnet", "OuderConnectBot.API.dll"]