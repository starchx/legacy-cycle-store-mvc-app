# Multi-stage Dockerfile for CycleStore.Web
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy solution and project files
COPY ["CycleStore.sln", "./"]
COPY ["CycleStore.Web/CycleStore.Web.csproj", "CycleStore.Web/"]
COPY ["CycleStore.Application/CycleStore.Application.csproj", "CycleStore.Application/"]
COPY ["CycleStore.Domain/CycleStore.Domain.csproj", "CycleStore.Domain/"]
COPY ["CycleStore.Infrastructure/CycleStore.Infrastructure.csproj", "CycleStore.Infrastructure/"]
COPY ["Directory.Build.props", "./"]

# Restore dependencies
RUN dotnet restore "CycleStore.sln"

# Copy all source code
COPY . .

# Build the application
ARG BUILD_CONFIGURATION=Release
WORKDIR /src/CycleStore.Web
RUN dotnet build "CycleStore.Web.csproj" -c $BUILD_CONFIGURATION -o /app/build --no-restore

# Stage 2: Publish
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "CycleStore.Web.csproj" -c $BUILD_CONFIGURATION -o /app/publish --no-restore \
    /p:UseAppHost=false \
    /p:PublishTrimmed=false \
    /p:PublishSingleFile=false

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime

# Install curl for health checks
RUN apt-get update && apt-get install -y curl && rm -rf /var/lib/apt/lists/*

# Create non-root user
RUN groupadd -r cyclestore && useradd -r -g cyclestore cyclestore

WORKDIR /app

# Copy published application
COPY --from=publish /app/publish .

# Set ownership
RUN chown -R cyclestore:cyclestore /app

# Switch to non-root user
USER cyclestore

# Expose ports
EXPOSE 8080
EXPOSE 8081

# Set environment variables
ENV ASPNETCORE_URLS=http://+:8080;https://+:8081
ENV ASPNETCORE_ENVIRONMENT=Production
ENV DOTNET_RUNNING_IN_CONTAINER=true
ENV DOTNET_USE_POLLING_FILE_WATCHER=true

# Health check
HEALTHCHECK --interval=30s --timeout=10s --start-period=60s --retries=3 \
    CMD curl -f http://localhost:8080/health || exit 1

# Entry point
ENTRYPOINT ["dotnet", "CycleStore.Web.dll"]
