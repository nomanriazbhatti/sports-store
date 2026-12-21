FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

# Copy project files first for Docker layer caching
COPY SportsStore.sln ./
COPY src/SportsStore.Web/SportsStore.Web.csproj src/SportsStore.Web/
COPY tests/SportsStore.Tests/SportsStore.Tests.csproj tests/SportsStore.Tests/
RUN dotnet restore src/SportsStore.Web/SportsStore.Web.csproj

# Copy source and publish Release build
COPY src/SportsStore.Web/ src/SportsStore.Web/
RUN dotnet publish src/SportsStore.Web/SportsStore.Web.csproj -c Release -o /app/publish --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final
WORKDIR /app

ENV ASPNETCORE_URLS=http://+:8080
EXPOSE 8080

# Note: running as root is intentional so Azure App Service /home/uploads storage remains writable
COPY --from=build /app/publish .
RUN mkdir -p /app/uploads

ENTRYPOINT ["dotnet", "SportsStore.Web.dll"]
