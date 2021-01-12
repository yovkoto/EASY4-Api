#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/core/aspnet:3.1-buster-slim AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/core/sdk:3.1-buster AS build
WORKDIR /src
COPY ["Light.Easy.Web.EPM.Api/Light.Easy.Web.EPM.Api.csproj", "Light.Easy.Web.EPM.Api/"]
COPY ["Light.Easy.Domain.DataAccess.Abstractions/Light.Easy.Domain.DataAccess.Abstractions.csproj", "Light.Easy.Domain.DataAccess.Abstractions/"]
COPY ["Light.Easy.Store.DataAccess/Light.Easy.Store.DataAccess.csproj", "Light.Easy.Store.DataAccess/"]
COPY ["Light.Easy.Domain.DataAccess/Light.Easy.Domain.DataAccess.csproj", "Light.Easy.Domain.DataAccess/"]
COPY ["Light.Easy.Store.DataAccess.Abstractions/Light.Easy.Store.DataAccess.Abstractions.csproj", "Light.Easy.Store.DataAccess.Abstractions/"]
COPY ["Light.Easy.Domain.Data/Light.Easy.Domain.Data.csproj", "Light.Easy.Domain.Data/"]
COPY ["Light.Easy.Domain.Shared/Light.Easy.Domain.Shared.csproj", "Light.Easy.Domain.Shared/"]
COPY ["Light.Easy.Domain/Light.Easy.Domain.csproj", "Light.Easy.Domain/"]
COPY ["Light.Easy.Domain.Web/Light.Easy.Domain.Web.csproj", "Light.Easy.Domain.Web/"]
COPY ["Light.Easy.Domain.Web.Mvc/Light.Easy.Domain.Web.Mvc.csproj", "Light.Easy.Domain.Web.Mvc/"]
COPY ["Light.Easy.Domain.Abstractions/Light.Easy.Domain.Abstractions.csproj", "Light.Easy.Domain.Abstractions/"]
COPY ["Light.Easy.Domain.Services.Mapping/Light.Easy.Domain.Services.Mapping.csproj", "Light.Easy.Domain.Services.Mapping/"]
COPY ["Light.Easy.Store.Domain/Light.Easy.Store.Domain.csproj", "Light.Easy.Store.Domain/"]
COPY ["Light.Easy.Store.BusinessLogic/Light.Easy.Store.BusinessLogic.csproj", "Light.Easy.Store.BusinessLogic/"]
COPY ["Light.Easy.Store.Domain.Models/Light.Easy.Store.Domain.DTO.csproj", "Light.Easy.Store.Domain.Models/"]
COPY ["Light.Easy.Domain.Data.DTO/Light.Easy.Domain.Data.DTO.csproj", "Light.Easy.Domain.Data.DTO/"]
RUN dotnet restore "Light.Easy.Web.EPM.Api/Light.Easy.Web.EPM.Api.csproj"
COPY . .
WORKDIR "/src/Light.Easy.Web.EPM.Api"
RUN dotnet build "Light.Easy.Web.EPM.Api.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "Light.Easy.Web.EPM.Api.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "Light.Easy.Web.EPM.Api.dll"]