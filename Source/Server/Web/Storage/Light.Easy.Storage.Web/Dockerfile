#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base

COPY ${HOST_HTTPS_PATH} ${ASPNETCORE_HTTPS_PATH}

WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

ENTRYPOINT ["dotnet", "Light.Easy.Storage.Web.dll"]