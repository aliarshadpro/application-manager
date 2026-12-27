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
COPY ["Api/Presentation/AliArshadPro.ApplicationManager.Api/AliArshadPro.ApplicationManager.Api.csproj", "Api/Presentation/AliArshadPro.ApplicationManager.Api/"]
COPY ["Api/Common/AliArshadPro.ApplicationManager.Common/AliArshadPro.ApplicationManager.Common.csproj", "Api/Common/AliArshadPro.ApplicationManager.Common/"]
COPY ["Api/Core/AliArshadPro.ApplicationManager.Application/AliArshadPro.ApplicationManager.Application.csproj", "Api/Core/AliArshadPro.ApplicationManager.Application/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationManager.Persistence/AliArshadPro.ApplicationManager.Persistence.csproj", "Api/Infrastructure/AliArshadPro.ApplicationManager.Persistence/"]
COPY ["Api/Core/AliArshadPro.ApplicationManager.Domain/AliArshadPro.ApplicationManager.Domain.csproj", "Api/Core/AliArshadPro.ApplicationManager.Domain/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationManager.EmailIntegration/AliArshadPro.ApplicationManager.EmailIntegration.csproj", "Api/Infrastructure/AliArshadPro.ApplicationManager.EmailIntegration/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationManager.Identity/AliArshadPro.ApplicationManager.Identity.csproj", "Api/Infrastructure/AliArshadPro.ApplicationManager.Identity/"]
COPY ["Api/Infrastructure/AliArshadPro.ApplicationManager.SmsGatewayIntegration/AliArshadPro.ApplicationManager.SmsGatewayIntegration.csproj", "Api/Infrastructure/AliArshadPro.ApplicationManager.SmsGatewayIntegration/"]
COPY ["AliArshadPro.ApplicationManager.ServiceDefaults/AliArshadPro.ApplicationManager.ServiceDefaults.csproj", "AliArshadPro.ApplicationManager.ServiceDefaults/"]
RUN dotnet restore "./Api/Presentation/AliArshadPro.ApplicationManager.Api/AliArshadPro.ApplicationManager.Api.csproj"
COPY . .
WORKDIR "/src/Api/Presentation/AliArshadPro.ApplicationManager.Api"
RUN dotnet build "./AliArshadPro.ApplicationManager.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

# This stage is used to publish the service project to be copied to the final stage
FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./AliArshadPro.ApplicationManager.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

# This stage is used in production or when running from VS in regular mode (Default when not using the Debug configuration)
FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "AliArshadPro.ApplicationManager.Api.dll"]