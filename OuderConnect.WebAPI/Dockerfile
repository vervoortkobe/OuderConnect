FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy WebAPI project files
COPY .\OuderConnect.WebAPI\OuderConnect.WebAPI.csproj ./
# Copy BLL project files
COPY .\OuderConnect.BLL\OuderConnect.BLL.csproj ./
# Copy DAL project files
COPY .\OuderConnect.DAL\OuderConnect.DAL.csproj .

# Restore dependencies
RUN dotnet restore

# Copy everything else and build
COPY . .
WORKDIR .\OuderConnect.WebAPI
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

# Create data directory
RUN mkdir -p /app/data

EXPOSE 80
ENTRYPOINT ["dotnet", "OuderConnect.WebAPI.dll"]