# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all csproj files first (mantém estrutura de diretórios para referências relativas)
COPY src/CloudGames.Games.Domain/CloudGames.Games.Domain.csproj src/CloudGames.Games.Domain/
COPY src/CloudGames.Games.Application/CloudGames.Games.Application.csproj src/CloudGames.Games.Application/
COPY src/CloudGames.Games.Infrastructure/CloudGames.Games.Infrastructure.csproj src/CloudGames.Games.Infrastructure/
COPY src/CloudGames.Games.Api/CloudGames.Games.Api.csproj src/CloudGames.Games.Api/

# Restore dependencies
RUN dotnet restore src/CloudGames.Games.Api/CloudGames.Games.Api.csproj

# Copy all source code (copia conteúdo, não o diretório src/)
COPY src/CloudGames.Games.Domain/ src/CloudGames.Games.Domain/
COPY src/CloudGames.Games.Application/ src/CloudGames.Games.Application/
COPY src/CloudGames.Games.Infrastructure/ src/CloudGames.Games.Infrastructure/
COPY src/CloudGames.Games.Api/ src/CloudGames.Games.Api/

# Restore again after copying source (to ensure all files are in place)
RUN dotnet restore src/CloudGames.Games.Api/CloudGames.Games.Api.csproj

# Build and publish
RUN dotnet publish src/CloudGames.Games.Api/CloudGames.Games.Api.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

EXPOSE 8080

ENTRYPOINT ["dotnet", "CloudGames.Games.Api.dll"]

