# Multi‑stage Dockerfile für .NET 10 (angepasst an Repo-Struktur)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
ENV DOTNET_RUNNING_IN_CONTAINER=true
RUN useradd -m -u 1000 appuser || true
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Kopiere nur die .csproj-Dateien (relativ zum Build‑Context = Repo-Root)
COPY ["WECOTE_Web_App/WECOTE_Web_App.csproj", "WECOTE_Web_App/"]
COPY ["WECOTE_Web_App/BuisnessLogik/BuisnessLogik.csproj", "WECOTE_Web_App/BuisnessLogik/"]

RUN dotnet restore "WECOTE_Web_App/WECOTE_Web_App.csproj"

# kompletten Quellcode kopieren
COPY . .

WORKDIR "/src/WECOTE_Web_App"
RUN dotnet build "WECOTE_Web_App.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "WECOTE_Web_App.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
RUN chown -R appuser:appuser /app
USER appuser

ENTRYPOINT ["dotnet", "WECOTE_Web_App.dll"]