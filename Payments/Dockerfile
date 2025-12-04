# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy all csproj files first (mantém estrutura de diretórios para referências relativas)
COPY src/CloudGames.Payments.Domain/CloudGames.Payments.Domain.csproj src/CloudGames.Payments.Domain/
COPY src/CloudGames.Payments.Application/CloudGames.Payments.Application.csproj src/CloudGames.Payments.Application/
COPY src/CloudGames.Payments.Infra/CloudGames.Payments.Infra.csproj src/CloudGames.Payments.Infra/
COPY src/CloudGames.Payments.Web/CloudGames.Payments.Web.csproj src/CloudGames.Payments.Web/

# Restore dependencies
RUN dotnet restore src/CloudGames.Payments.Web/CloudGames.Payments.Web.csproj

# Copy all source code (copia conteúdo, não o diretório src/)
COPY src/CloudGames.Payments.Domain/ src/CloudGames.Payments.Domain/
COPY src/CloudGames.Payments.Application/ src/CloudGames.Payments.Application/
COPY src/CloudGames.Payments.Infra/ src/CloudGames.Payments.Infra/
COPY src/CloudGames.Payments.Web/ src/CloudGames.Payments.Web/

# Restore again after copying source (to ensure all files are in place)
RUN dotnet restore src/CloudGames.Payments.Web/CloudGames.Payments.Web.csproj

# Build and publish
RUN dotnet publish src/CloudGames.Payments.Web/CloudGames.Payments.Web.csproj -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080 \
    DOTNET_SYSTEM_GLOBALIZATION_INVARIANT=false

EXPOSE 8080

ENTRYPOINT ["dotnet", "CloudGames.Payments.Web.dll"]

