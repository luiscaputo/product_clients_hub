FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["ProductClientsHub.API/ProductClientsHub.API.csproj", "ProductClientsHub.API/"]
RUN dotnet restore "ProductClientsHub.API/ProductClientsHub.API.csproj"
COPY . .
WORKDIR "/src/ProductClientsHub.API"
RUN dotnet build "./ProductClientsHub.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./ProductClientsHub.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "ProductClientsHub.API.dll"]
