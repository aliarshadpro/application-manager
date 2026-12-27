# See https://aka.ms/customizecontainer to learn how to customize your debug container and how Visual Studio uses this Dockerfile to build your images for faster debugging.

# This stage is used when running from VS in fast mode (Default for Debug configuration)
FROM mcr.microsoft.com/dotnet/runtime:10.0 AS base
USER $APP_UID
WORKDIR /app


# This stage is used to build the service project
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Directory.Packages.props", "."]
COPY ["Api/Workers/AliArshadPro.ApplicationAliArshadPro.MigrationService/AliArshadPro.ApplicationAliArshadPro.MigrationService.csproj", "Api/Workers/AliArshadPro.ApplicationAliArshadPro.MigrationService/"]
COPY ["AliArshadPro.ApplicationAliArshadPro.ServiceDefaults/AliArshadPro.ApplicationAliArshadPro.ServiceDefaults.csproj", "AliArshadPro.ApplicationAliArshadPro.ServiceDefaults/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Identity/AliArshadPro.ApplicationAliArshadPro.Identity.csproj", "Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Identity/"]
COPY ["Api/Common/AliArshadPro.ApplicationAliArshadPro.Common/AliArshadPro.ApplicationAliArshadPro.Common.csproj", "Api/Common/AliArshadPro.ApplicationAliArshadPro.Common/"]
COPY ["Api/Core/AliArshadPro.ApplicationAliArshadPro.Application/AliArshadPro.ApplicationAliArshadPro.Application.csproj", "Api/Core/AliArshadPro.ApplicationAliArshadPro.Application/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Persistence/AliArshadPro.ApplicationAliArshadPro.Persistence.csproj", "Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Persistence/"]
COPY ["Api/Core/AliArshadPro.ApplicationAliArshadPro.Domain/AliArshadPro.ApplicationAliArshadPro.Domain.csproj", "Api/Core/AliArshadPro.ApplicationAliArshadPro.Domain/"]
RUN dotnet restore "./Api/Workers/AliArshadPro.ApplicationAliArshadPro.MigrationService/AliArshadPro.ApplicationAliArshadPro.MigrationService.csproj"
COPY . .
WORKDIR "/src/Api/Workers/AliArshadPro.ApplicationAliArshadPro.MigrationService"
RUN dotnet build "./AliArshadPro.ApplicationAliArshadPro.MigrationService.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AliArshadPro.ApplicationAliArshadPro.MigrationService.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AliArshadPro.ApplicationAliArshadPro.MigrationService.dll"]