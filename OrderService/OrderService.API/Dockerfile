# ---------- Build stage ----------
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Clean NuGet config (no Windows paths)
RUN printf "<?xml version=\"1.0\" encoding=\"utf-8\"?>\n<configuration>\n  <packageSources>\n    <clear />\n    <add key=\"nuget.org\" value=\"https://api.nuget.org/v3/index.json\" />\n  </packageSources>\n</configuration>" > NuGet.Config

# Copy project files
COPY OrderService/OrderService.API/OrderService.API.csproj OrderService/OrderService.API/
COPY OrderService/OrderService.Application/*.csproj OrderService/OrderService.Application/
COPY OrderService/OrderService.Domain/*.csproj OrderService/OrderService.Domain/
COPY OrderService/OrderService.Infrastructure/*.csproj OrderService/OrderService.Infrastructure/

# Restore explicitly
RUN dotnet restore OrderService/OrderService.API/OrderService.API.csproj \
    --configfile NuGet.Config

# Copy full source
COPY OrderService/ OrderService/

# ✅ Publish WITH restore (important)
RUN dotnet publish OrderService/OrderService.API/OrderService.API.csproj \
    -c Release \
    -o /app/publish \
    --configfile NuGet.Config

# ---------- Runtime stage ----------
FROM mcr.microsoft.com/dotnet/aspnet:8.0
WORKDIR /app

COPY --from=build /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "OrderService.API.dll"]