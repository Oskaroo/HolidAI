FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src

COPY . .
WORKDIR /src/src/Services/Notifications
RUN dotnet restore Notifications.API/Notifications.API.csproj
RUN dotnet build Notifications.API/Notifications.API.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish Notifications.API/Notifications.API.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS runtime
WORKDIR /app

RUN apt-get update && apt-get install -y --no-install-recommends curl \
    && rm -rf /var/lib/apt/lists/*

COPY --from=publish /app/publish .

EXPOSE 8080

ENTRYPOINT ["dotnet", "Notifications.API.dll"]
