# Compila y publica la API
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY . .
RUN dotnet restore src/Nous.Adapters.WebApi/Nous.Adapters.WebApi.csproj
RUN dotnet publish src/Nous.Adapters.WebApi/Nous.Adapters.WebApi.csproj \
    --configuration Release \
    --output /app/publish \
    --no-restore

# Imagen de ejecución
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app

COPY --from=build /app/publish .
ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

ENTRYPOINT ["dotnet", "Nous.Adapters.WebApi.dll"]
