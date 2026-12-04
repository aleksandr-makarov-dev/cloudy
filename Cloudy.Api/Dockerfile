FROM mcr.microsoft.com/dotnet/aspnet:11.0 AS base
USER $APP_UID
WORKDIR /app
EXPOSE 8080
EXPOSE 8081

FROM mcr.microsoft.com/dotnet/sdk:11.0 AS build
ARG BUILD_CONFIGURATION=Release
WORKDIR /src
COPY ["Cloudy.Api/Cloudy.Api.csproj", "Cloudy.Api/"]
COPY ["Cloudy.Application/Cloudy.Application.csproj", "Cloudy.Application/"]
COPY ["Cloudy.Domain/Cloudy.Domain.csproj", "Cloudy.Domain/"]
COPY ["Cloudy.Infrastructure/Cloudy.Infrastructure.csproj", "Cloudy.Infrastructure/"]
RUN dotnet restore "Cloudy.Api/Cloudy.Api.csproj"
COPY . .
WORKDIR "/src/Cloudy.Api"
RUN dotnet build "./Cloudy.Api.csproj" -c $BUILD_CONFIGURATION -o /app/build

FROM build AS publish
ARG BUILD_CONFIGURATION=Release
RUN dotnet publish "./Cloudy.Api.csproj" -c $BUILD_CONFIGURATION -o /app/publish /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Cloudy.Api.dll"]
