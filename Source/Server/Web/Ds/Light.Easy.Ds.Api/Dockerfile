FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

RUN apt-get update && apt-get install -y libgdiplus

ENTRYPOINT ["dotnet", "Light.Easy.Ds.Api.dll"]