#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["Light.Easy.Web.Gateway/Light.Easy.Web.Gateway.csproj", "Light.Easy.Web.Gateway/"]
COPY ["Light.Easy.Domain.Shared/Light.Easy.Domain.Shared.csproj", "Light.Easy.Domain.Shared/"]
COPY ["Light.Easy.Domain.Abstractions/Light.Easy.Domain.Abstractions.csproj", "Light.Easy.Domain.Abstractions/"]
COPY ["Light.Easy.Domain.Services.Mapping/Light.Easy.Domain.Services.Mapping.csproj", "Light.Easy.Domain.Services.Mapping/"]
RUN dotnet restore "Light.Easy.Web.Gateway/Light.Easy.Web.Gateway.csproj"
COPY . .
WORKDIR "/src/Light.Easy.Web.Gateway"
RUN dotnet build "Light.Easy.Web.Gateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Light.Easy.Web.Gateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Light.Easy.Web.Gateway.dll"]