FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
RUN apt-get update && apt-get install -y curl && \
    curl -fsSL https://deb.nodesource.com/setup_22.x | bash - && \
    apt-get install -y nodejs

WORKDIR /src
COPY ["warehouse-manager.Server/warehouse-manager.Server.csproj", "warehouse-manager.Server/"]
COPY ["warehouse-manager.client/warehouse-manager.client.esproj", "warehouse-manager.client/"]
RUN dotnet restore "warehouse-manager.Server/warehouse-manager.Server.csproj"

COPY . .
WORKDIR "/src/warehouse-manager.Server"
RUN dotnet publish "warehouse-manager.Server.csproj" -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS final
WORKDIR /app
EXPOSE 8080
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "warehouse-manager.Server.dll"]