FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base

WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

ENTRYPOINT ["dotnet", "Light.Easy.EposParser.Web.dll"]