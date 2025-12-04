# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all csproj files first (mantém estrutura de diretórios para referências relativas)
COPY src/CloudGames.Users.Domain/CloudGames.Users.Domain.csproj src/CloudGames.Users.Domain/
COPY src/CloudGames.Users.Application/CloudGames.Users.Application.csproj src/CloudGames.Users.Application/
COPY src/CloudGames.Users.Infra/CloudGames.Users.Infra.csproj src/CloudGames.Users.Infra/
COPY src/CloudGames.Users.Web/CloudGames.Users.Web.csproj src/CloudGames.Users.Web/

# Restore dependencies
RUN dotnet restore src/CloudGames.Users.Web/CloudGames.Users.Web.csproj

# Copy all source code (copia conteúdo, não o diretório src/)
COPY src/CloudGames.Users.Domain/ src/CloudGames.Users.Domain/
COPY src/CloudGames.Users.Application/ src/CloudGames.Users.Application/
COPY src/CloudGames.Users.Infra/ src/CloudGames.Users.Infra/
COPY src/CloudGames.Users.Web/ src/CloudGames.Users.Web/

# Restore again after copying source (to ensure all files are in place)
RUN dotnet restore src/CloudGames.Users.Web/CloudGames.Users.Web.csproj

# Build and publish
RUN dotnet publish src/CloudGames.Users.Web/CloudGames.Users.Web.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

EXPOSE 8080

ENTRYPOINT ["dotnet", "CloudGames.Users.Web.dll"]

