#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["Docker/Osf/Light.Easy.Osf.Api/Light.Easy.Osf.Api.csproj", "Docker/Osf/Light.Easy.Osf.Api/"]
COPY ["Docker/Osf/Light.Easy.Osf.BusinessLogic/Light.Easy.Osf.BusinessLogic.csproj", "Docker/Osf/Light.Easy.Osf.BusinessLogic/"]
COPY ["Docker/Osf/Light.Easy.Osf.BusinessLogic.Abstractions/Light.Easy.Osf.BusinessLogic.Abstractions.csproj", "Docker/Osf/Light.Easy.Osf.BusinessLogic.Abstractions/"]
RUN dotnet restore "Docker/Osf/Light.Easy.Osf.Api/Light.Easy.Osf.Api.csproj"
COPY . .
WORKDIR "/src/Docker/Osf/Light.Easy.Osf.Api"
RUN dotnet build "Light.Easy.Osf.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Light.Easy.Osf.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Light.Easy.Osf.Api.dll"]