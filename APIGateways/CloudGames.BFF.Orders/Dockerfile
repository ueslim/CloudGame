# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj file and restore
COPY CloudGames.BFF.Orders/CloudGames.BFF.Orders.csproj CloudGames.BFF.Orders/
RUN dotnet restore CloudGames.BFF.Orders/CloudGames.BFF.Orders.csproj

# Copy source code
COPY CloudGames.BFF.Orders/ ./CloudGames.BFF.Orders/

# Build and publish
WORKDIR /src/CloudGames.BFF.Orders
RUN dotnet build -c Release -o /app/build && \
    dotnet publish -c Release -o /app/publish --no-restore

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .

ENV ASPNETCORE_URLS=http://+:8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "CloudGames.BFF.Orders.dll"]

