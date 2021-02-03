#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /src
COPY ["Light.Easy.Web.Store/Light.Easy.Web.Store.csproj", "Light.Easy.Web.Store/"]
COPY ["Light.Easy.Domain.Messaging/Light.Easy.Domain.Messaging.csproj", "Light.Easy.Domain.Messaging/"]
COPY ["Light.Easy.Domain.Shared/Light.Easy.Domain.Shared.csproj", "Light.Easy.Domain.Shared/"]
COPY ["Light.Easy.Domain.Abstractions/Light.Easy.Domain.Abstractions.csproj", "Light.Easy.Domain.Abstractions/"]
COPY ["Light.Easy.Domain.Services.Mapping/Light.Easy.Domain.Services.Mapping.csproj", "Light.Easy.Domain.Services.Mapping/"]
COPY ["Light.Easy.Domain.Messaging.Abstractions/Light.Easy.Domain.Messaging.Abstractions.csproj", "Light.Easy.Domain.Messaging.Abstractions/"]
COPY ["Light.Easy.Domain.Data.DTO/Light.Easy.Domain.Data.DTO.csproj", "Light.Easy.Domain.Data.DTO/"]
COPY ["Light.Easy.Domain.Data/Light.Easy.Domain.Data.csproj", "Light.Easy.Domain.Data/"]
RUN dotnet restore "Light.Easy.Web.Store/Light.Easy.Web.Store.csproj"
COPY . .
WORKDIR "/src/Light.Easy.Web.Store"
RUN dotnet build "Light.Easy.Web.Store.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Light.Easy.Web.Store.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Light.Easy.Web.Store.dll"]