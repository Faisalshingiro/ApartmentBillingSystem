# Build Stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore
COPY ApartmentBillingSystem.csproj .
RUN dotnet restore ApartmentBillingSystem.csproj

# Copy everything and build
COPY . .
RUN dotnet build ApartmentBillingSystem.csproj -c Release -o /app/build

# Publish Stage
FROM build AS publish
RUN dotnet publish ApartmentBillingSystem.csproj -c Release -o /app/publish

# Runtime Stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app

EXPOSE 80
EXPOSE 443

ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__DefaultConnection="Data Source=(localdb)\\MSSQLLocalDB;Initial Catalog=HostelBillingDB;Integrated Security=True;Encrypt=True;TrustServerCertificate=True;"

COPY --from=publish /app/publish .

ENTRYPOINT ["dotnet", "ApartmentBillingSystem.dll"]
