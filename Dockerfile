# Use SDK image to build the app
FROM mcr.microsoft.com/dotnet/sdk:9.0 AS build
WORKDIR /app

# Copy solution and project files
COPY CodeToDocs.slnx ./
COPY src/CodeToDocs.Api/*.csproj ./src/CodeToDocs.Api/
COPY src/CodeToDocs.Application/*.csproj ./src/CodeToDocs.Application/
COPY src/CodeToDocs.Domain/*.csproj ./src/CodeToDocs.Domain/
COPY src/CodeToDocs.Infrastructure/*.csproj ./src/CodeToDocs.Infrastructure/

# Restore dependencies
RUN dotnet restore

# Copy everything else and build
COPY . .
RUN dotnet publish src/CodeToDocs.Api/CodeToDocs.Api.csproj -c Release -o /app/publish

# Use runtime image
FROM mcr.microsoft.com/dotnet/aspnet:9.0 AS runtime
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "CodeToDocs.Api.dll"]
