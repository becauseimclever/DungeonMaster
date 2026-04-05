# Multi-stage Dockerfile for DungeonMaster
# Builds from source and creates optimized runtime image
# Supports multi-architecture builds (amd64, arm64)

# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
ARG VERSION=0.0.0-docker
WORKDIR /build

# Copy project files for restore
COPY ["Directory.Build.props", "./"]
COPY ["stylecop.json", "./"]
COPY ["src/DungeonMaster.Core/DungeonMaster.Core.csproj", "src/DungeonMaster.Core/"]
COPY ["src/DungeonMaster.Shared/DungeonMaster.Shared.csproj", "src/DungeonMaster.Shared/"]
COPY ["src/DungeonMaster.Infrastructure/DungeonMaster.Infrastructure.csproj", "src/DungeonMaster.Infrastructure/"]
COPY ["src/DungeonMaster.Api/DungeonMaster.Api.csproj", "src/DungeonMaster.Api/"]
COPY ["src/DungeonMaster.Web/DungeonMaster.Web.csproj", "src/DungeonMaster.Web/"]
COPY ["src/DungeonMaster.Bot/DungeonMaster.Bot.csproj", "src/DungeonMaster.Bot/"]

# Restore dependencies
RUN dotnet restore "src/DungeonMaster.Api/DungeonMaster.Api.csproj"

# Copy all source code
COPY ["src/", "src/"]

# Publish (combines build and publish in one step to avoid path issues)
# Pass VERSION to override MinVer (which can't read .git in Docker)
RUN dotnet publish "src/DungeonMaster.Api/DungeonMaster.Api.csproj" \
    -c ${BUILD_CONFIGURATION} \
    -o /app/publish \
    --no-restore \
    /p:UseAppHost=false \
    /p:MinVerVersionOverride=${VERSION}

# Runtime stage — chiseled-extra: distroless Ubuntu Noble with ICU globalization data,
# non-root (UID 1654) by default, no shell/package manager.
# The -extra variant is required because the app uses culture-aware localization (en-US).
FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble-chiseled-extra AS runtime
WORKDIR /app

# Copy published application
COPY --from=build /app/publish .

# Expose port
EXPOSE 8080

# Environment variables (can be overridden at runtime)
ENV ASPNETCORE_URLS=http://+:8080
ENV ASPNETCORE_ENVIRONMENT=Production
# Disable globalization-invariant mode so ICU cultures (en-US) work correctly.
# The chiseled-extra image includes ICU but still defaults to invariant mode.
ENV DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

# No HEALTHCHECK — chiseled images have no shell or curl.
# Health monitoring via docker-compose or external access to /health endpoint.

# Entry point
ENTRYPOINT ["dotnet", "DungeonMaster.Api.dll"]
