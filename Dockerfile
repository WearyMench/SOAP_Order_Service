# Build stage
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src

# Copy csproj and restore dependencies
COPY ["SOAP_Order_Service.csproj", "./"]
RUN dotnet restore "SOAP_Order_Service.csproj"

# Copy everything else and build
COPY . .
WORKDIR "/src"
RUN dotnet build "SOAP_Order_Service.csproj" -c Release -o /app/build

# Publish stage
FROM build AS publish
RUN dotnet publish "SOAP_Order_Service.csproj" -c Release -o /app/publish /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS final
WORKDIR /app
EXPOSE 80
EXPOSE 8080

# Copy published app
COPY --from=publish /app/publish .

# Set environment to Production by default
ENV ASPNETCORE_ENVIRONMENT=Production
ENV ASPNETCORE_URLS=http://+:80

ENTRYPOINT ["dotnet", "SOAP_Order_Service.dll"]
