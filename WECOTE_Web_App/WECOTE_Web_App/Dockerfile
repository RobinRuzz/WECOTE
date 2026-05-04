# Multi‑stage Dockerfile für .NET 10 (angepasst an Repo-Struktur)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
ENV DOTNET_RUNNING_IN_CONTAINER=true
# Erzeuge non-root User, aber wechsle erst am Ende in final stage
RUN useradd -m -u 1000 appuser || true
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy only project files needed für restore (relativ zum Build‑Context = Repo‑Root)
COPY ["WECOTE_Web_App/WECOTE_Web_App.csproj", "WECOTE_Web_App/"]
COPY ["BuisnessLogik/BuisnessLogik.csproj", "BuisnessLogik/"]

RUN dotnet restore "WECOTE_Web_App/WECOTE_Web_App.csproj"

# Copy remaining sources
COPY . .

WORKDIR "/src/WECOTE_Web_App"
RUN dotnet build "WECOTE_Web_App.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "WECOTE_Web_App.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
# Kopiere publish output (wird als root ausgeführt) und setze Rechte
COPY --from=publish /app/publish .
RUN chown -R appuser:appuser /app
USER appuser

ENTRYPOINT ["dotnet", "WECOTE_Web_App.dll"]