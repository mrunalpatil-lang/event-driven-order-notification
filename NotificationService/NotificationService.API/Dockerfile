# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Clean NuGet config (no Windows paths)
RUN printf "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<configuration>\n  <packageSources>\n    <clear />\n    <add key=\"nuget.org\" value=\"https://api.nuget.org/v3/index.json\" />\n  </packageSources>\n</configuration>" > NuGet.Config

# Copy project files
COPY NotificationService/NotificationService.API/NotificationService.API.csproj NotificationService/NotificationService.API/
COPY NotificationService/NotificationService.Application/*.csproj NotificationService/NotificationService.Application/
COPY NotificationService/NotificationService.Domain/*.csproj NotificationService/NotificationService.Domain/
COPY NotificationService/NotificationService.Infrastructure/*.csproj NotificationService/NotificationService.Infrastructure/

# Restore
RUN dotnet restore NotificationService/NotificationService.API/NotificationService.API.csproj \
    --configfile NuGet.Config

# Copy source
COPY NotificationService/ NotificationService/

# ✅ Publish WITH restore
RUN dotnet publish NotificationService/NotificationService.API/NotificationService.API.csproj \
    -c Release \
    -o /app/publish \
    --configfile NuGet.Config

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "NotificationService.API.dll"]