FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS base
WORKDIR /app
EXPOSE 6125

ENV ASPNETCORE_URLS=http://+:6125

FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src

COPY ["ContentService.Core.csproj", "./"]
RUN dotnet restore "ContentService.Core.csproj"

COPY . .
RUN dotnet publish "ContentService.Core.csproj" \
    --configuration Release \
    --output /app/publish \
    /p:UseAppHost=false

FROM base AS final
WORKDIR /app
COPY --from=build /app/publish .
ENTRYPOINT ["dotnet", "ContentService.Core.dll"]
