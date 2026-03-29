FROM mcr.microsoft.com/dotnet/sdk:10.0-noble AS build
WORKDIR /src

COPY . .
WORKDIR /src/src/ApiGateways/HolidAI.ApiGateway
RUN dotnet restore HolidAI.ApiGateway.csproj
RUN dotnet build HolidAI.ApiGateway.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish HolidAI.ApiGateway.csproj -c Release -o /app/publish /p:UseAppHost=false

FROM mcr.microsoft.com/dotnet/aspnet:10.0-noble AS runtime
WORKDIR /app
COPY --from=publish /app/publish .

EXPOSE 8080
ENTRYPOINT ["dotnet", "HolidAI.ApiGateway.dll"]
