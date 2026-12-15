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
COPY ["Prototype.Workshop.Backend.Api/Prototype.Workshop.Backend.Api.csproj","Prototype.Workshop.Backend.Api/"]
COPY ["Prototype.Workshop.Backend.Services/Prototype.Workshop.Backend.Services.csproj","Prototype.Workshop.Backend.Services/"]
COPY ["Prototype.Workshop.Backend.TransferModels/Prototype.Workshop.Backend.TransferModels.csproj","Prototype.Workshop.Backend.TransferModels/"]
COPY ["Prototype.Workshop.BusinessLogic/Prototype.Workshop.BusinessLogic.csproj","Prototype.Workshop.BusinessLogic/"]
COPY ["Prototype.Workshop.Persistence/Prototype.Workshop.Persistence.csproj","Prototype.Workshop.Persistence/"]
COPY ["Prototype.Workshop.Backend.DomainModels/Prototype.Workshop.Backend.DomainModels.csproj","Prototype.Workshop.Backend.DomainModels/"]
COPY ["Prototype.Workshop.Frontend.ViewModels/Prototype.Workshop.Frontend.ViewModels.csproj","Prototype.Workshop.Frontend.ViewModels/"]
RUN dotnet restore "./Prototype.Workshop.Backend.Api/Prototype.Workshop.Backend.Api.csproj"
COPY . .
WORKDIR "/src/Prototype.Workshop.Backend.Api"
RUN dotnet build "./Prototype.Workshop.Backend.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Prototype.Workshop.Backend.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Prototype.Workshop.Backend.Api.dll"]