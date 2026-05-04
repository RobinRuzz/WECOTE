# Multi‑stage Dockerfile für .NET 10
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
ENV DOTNET_RUNNING_IN_CONTAINER=true

# --- FIX: Installation mit Retry-Logik gegen Netzwerk-Timeouts ---
USER root
RUN for i in 1 2 3 4 5; do \
      apt-get update && break || \
      (echo "Retry apt-get update: Versuch $i" && sleep 5); \
    done && \
    apt-get install -y libgssapi-krb5-2 && \
    rm -rf /var/lib/apt/lists/*

# Erstelle non-root User
RUN useradd -m -s /bin/bash appuser
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# .csproj Dateien kopieren
COPY ["WECOTE_Web_App/WECOTE_Web_App/WECOTE_Web_App.Api.csproj", "WECOTE_Web_App/"]
COPY ["WECOTE_Web_App/BuisnessLogik/WECOTE_Web_App.BuisnessLogic.csproj", "BuisnessLogik/"]

RUN dotnet restore "WECOTE_Web_App/WECOTE_Web_App.Api.csproj"

# gesamten Quellcode kopieren
COPY . .

WORKDIR "/src/WECOTE_Web_App"
RUN dotnet build "WECOTE_Web_App.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "WECOTE_Web_App.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
# Kopiere publish output
COPY --chown=appuser:appuser --from=publish /app/publish .
# Kopiere appsettings.Production.json
COPY --chown=appuser:appuser "WECOTE_Web_App/WECOTE_Web_App/appsettings.Production.json" .
USER appuser

ENTRYPOINT ["dotnet", "WECOTE_Web_App.Api.dll"]