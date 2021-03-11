#See https://aka.ms/containerfastmode to understand how Visual Studio uses this Dockerfile to build your images for faster debugging.

FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base

WORKDIR /build2

COPY ${HOST_HTTPS_PATH} .

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

ENTRYPOINT ["dotnet", "Light.Easy.Storage.Web.dll"]