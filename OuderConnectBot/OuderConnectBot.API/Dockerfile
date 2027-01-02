FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["OuderConnectBot.API/OuderConnectBot.API.csproj", "OuderConnectBot.API/"]
COPY ["OuderConnectBot.Core/OuderConnectBot.Core.csproj", "OuderConnectBot.Core/"]

RUN dotnet restore "OuderConnectBot.API/OuderConnectBot.API.csproj"

COPY . .
WORKDIR /src/OuderConnectBot.API
RUN dotnet publish "OuderConnectBot.API.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=5001
ENV DOTNET_EnableDiagnostics=0
EXPOSE 5001

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "OuderConnectBot.API.dll"]
