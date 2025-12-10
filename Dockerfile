# Build stage
FROM mcr.microsoft.com/dotnet/sdk:7.0 AS build
WORKDIR /src

# Copy csproj and restore as distinct layers
COPY ["ApartmentBillingSystem.csproj", "./"]
RUN dotnet restore "ApartmentBillingSystem.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src"
RUN dotnet build "ApartmentBillingSystem.csproj" -c Release -o /app/build

# Publish the app
FROM build AS publish
RUN dotnet publish "ApartmentBillingSystem.csproj" -c Release -o /app/publish

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:7.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 443

# Set environment variables for database connection
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ConnectionStrings__DefaultConnection="Server=db;Database=ApartmentBillingSystem;User=sa;Password=YourStrong@Passw0rd;TrustServerCertificate=True;"

# Copy the published app
COPY --from=publish /app/publish .

# Set the entry point
ENTRYPOINT ["dotnet", "ApartmentBillingSystem.dll"]
