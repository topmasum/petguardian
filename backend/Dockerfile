# PetGuardian API - production image (used by Render).
# Build context: the backend/ folder.

# ---------- 1. build ----------
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Restore first (cached as long as the project files don't change)
COPY Directory.Build.props ./
COPY src/PetGuardian.Domain/PetGuardian.Domain.csproj src/PetGuardian.Domain/
COPY src/PetGuardian.Application/PetGuardian.Application.csproj src/PetGuardian.Application/
COPY src/PetGuardian.Infrastructure/PetGuardian.Infrastructure.csproj src/PetGuardian.Infrastructure/
COPY src/PetGuardian.API/PetGuardian.API.csproj src/PetGuardian.API/
RUN dotnet restore src/PetGuardian.API/PetGuardian.API.csproj

COPY src/ src/
RUN dotnet publish src/PetGuardian.API/PetGuardian.API.csproj -c Release -o /app --no-restore /p:UseAppHost=false

# ---------- 2. run ----------
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app
COPY --from=build /app .

ENV ASPNETCORE_ENVIRONMENT=Production \
    # Render terminates HTTPS and forwards the request; trust its X-Forwarded-* headers
    ASPNETCORE_FORWARDEDHEADERS_ENABLED=true \
    DOTNET_RUNNING_IN_CONTAINER=true

# Run as the built-in non-root user
USER $APP_UID

# Render tells the app which port to use in $PORT (default 10000)
EXPOSE 10000
ENTRYPOINT ["sh", "-c", "ASPNETCORE_HTTP_PORTS=${PORT:-10000} exec dotnet PetGuardian.API.dll"]
