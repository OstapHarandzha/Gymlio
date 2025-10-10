FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
USER app
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src

# Copy all project files
COPY ["Gymlio.API/Gymlio.API.csproj", "Gymlio.API/"]
COPY ["Gymlio.Application/Gymlio.Application.csproj", "Gymlio.Application/"]
COPY ["Gymlio.Domain/Gymlio.Domain.csproj", "Gymlio.Domain/"]
COPY ["Gymlio.Infrastructure/Gymlio.Infrastructure.csproj", "Gymlio.Infrastructure/"]

# Restore dependencies
RUN dotnet restore "Gymlio.API/Gymlio.API.csproj"

# Copy all source code
COPY . .

# Build the API project
WORKDIR "/src/Gymlio.API"
RUN dotnet build "Gymlio.API.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "Gymlio.API.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Gymlio.API.dll"]