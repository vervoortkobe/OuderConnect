FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy Bot.Core project files
COPY .\OuderConnectBot.Core\OuderConnectBot.Core.csproj ./

# Restore dependencies
RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR .\OuderConnectBot.Core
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

EXPOSE 8080
ENTRYPOINT ["dotnet", "OuderConnectBot.Core.dll"]