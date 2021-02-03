#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.
FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["Gateways/Light.Easy.Products.Gateway/Light.Easy.Products.Gateway.csproj", "Gateways/Light.Easy.Products.Gateway/"]
COPY ["Light.Easy.Domain.Shared/Light.Easy.Domain.Shared.csproj", "Light.Easy.Domain.Shared/"]
COPY ["Light.Easy.Domain.Abstractions/Light.Easy.Domain.Abstractions.csproj", "Light.Easy.Domain.Abstractions/"]
COPY ["Light.Easy.Domain.Services.Mapping/Light.Easy.Domain.Services.Mapping.csproj", "Light.Easy.Domain.Services.Mapping/"]
COPY ["Light.Easy.Domain.Data.DTO/Light.Easy.Domain.Data.DTO.csproj", "Light.Easy.Domain.Data.DTO/"]
COPY ["Light.Easy.Domain.Data/Light.Easy.Domain.Data.csproj", "Light.Easy.Domain.Data/"]
RUN dotnet restore "Gateways/Light.Easy.Products.Gateway/Light.Easy.Products.Gateway.csproj"
COPY . .
WORKDIR "/src/Gateways/Light.Easy.Products.Gateway"
RUN dotnet build "Light.Easy.Products.Gateway.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Light.Easy.Products.Gateway.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Light.Easy.Products.Gateway.dll"]