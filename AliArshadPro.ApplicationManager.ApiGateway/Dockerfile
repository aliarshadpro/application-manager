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
COPY ["Directory.Packages.props", "."]
COPY ["AliArshadPro.ApplicationAliArshadPro.ApiGateway/AliArshadPro.ApplicationAliArshadPro.ApiGateway.csproj", "AliArshadPro.ApplicationAliArshadPro.ApiGateway/"]
COPY ["Api/Common/AliArshadPro.ApplicationAliArshadPro.Common/AliArshadPro.ApplicationAliArshadPro.Common.csproj", "Api/Common/AliArshadPro.ApplicationAliArshadPro.Common/"]
COPY ["Api/Core/AliArshadPro.ApplicationAliArshadPro.Domain/AliArshadPro.ApplicationAliArshadPro.Domain.csproj", "Api/Core/AliArshadPro.ApplicationAliArshadPro.Domain/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Identity/AliArshadPro.ApplicationAliArshadPro.Identity.csproj", "Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Identity/"]
COPY ["Api/Core/AliArshadPro.ApplicationAliArshadPro.Application/AliArshadPro.ApplicationAliArshadPro.Application.csproj", "Api/Core/AliArshadPro.ApplicationAliArshadPro.Application/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Persistence/AliArshadPro.ApplicationAliArshadPro.Persistence.csproj", "Api/Infrastructure/AliArshadPro.ApplicationAliArshadPro.Persistence/"]
COPY ["AliArshadPro.ApplicationAliArshadPro.ServiceDefaults/AliArshadPro.ApplicationAliArshadPro.ServiceDefaults.csproj", "AliArshadPro.ApplicationAliArshadPro.ServiceDefaults/"]
RUN dotnet restore "./AliArshadPro.ApplicationAliArshadPro.ApiGateway/AliArshadPro.ApplicationAliArshadPro.ApiGateway.csproj"
COPY . .
WORKDIR "/src/AliArshadPro.ApplicationAliArshadPro.ApiGateway"
RUN dotnet build "./AliArshadPro.ApplicationAliArshadPro.ApiGateway.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AliArshadPro.ApplicationAliArshadPro.ApiGateway.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AliArshadPro.ApplicationAliArshadPro.ApiGateway.dll"]