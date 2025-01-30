FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

ENTRYPOINT ["dotnet", "Light.Easy.Web.Support.Api.dll"]