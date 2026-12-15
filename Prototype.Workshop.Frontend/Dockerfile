# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Prototype.Workshop.Frontend/Prototype.Workshop.Frontend.csproj","Prototype.Workshop.Frontend/"]
COPY ["Prototype.Workshop.Frontend.Components/Prototype.Workshop.Frontend.Components.csproj","Prototype.Workshop.Frontend.Components/"]
COPY ["Prototype.Workshop.Frontend.Shared/Prototype.Workshop.Frontend.Shared.csproj","Prototype.Workshop.Frontend.Shared/"]
COPY ["Prototype.Workshop.Frontend.ViewModels/Prototype.Workshop.Frontend.ViewModels.csproj","Prototype.Workshop.Frontend.ViewModels/"]
RUN dotnet restore "./Prototype.Workshop.Frontend/Prototype.Workshop.Frontend.csproj"
COPY . .
WORKDIR "/src/Prototype.Workshop.Frontend"
RUN dotnet build "./Prototype.Workshop.Frontend.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Prototype.Workshop.Frontend.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Prototype.Workshop.Frontend.dll"]