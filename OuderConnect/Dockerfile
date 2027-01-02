FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["OuderConnect.WebAPI/OuderConnect.WebAPI.csproj", "OuderConnect.WebAPI/"]
COPY ["OuderConnect.BLL/OuderConnect.BLL.csproj", "OuderConnect.BLL/"]
COPY ["OuderConnect.DAL/OuderConnect.DAL.csproj", "OuderConnect.DAL/"]

RUN dotnet restore "OuderConnect.WebAPI/OuderConnect.WebAPI.csproj"

COPY . .
WORKDIR /src/OuderConnect.WebAPI
RUN dotnet publish "OuderConnect.WebAPI.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
ENV ASPNETCORE_HTTP_PORTS=8080
ENV DOTNET_EnableDiagnostics=0
RUN mkdir -p /app/data
EXPOSE 8080

COPY --from=build /app/publish .

ENTRYPOINT ["dotnet", "OuderConnect.WebAPI.dll"]
