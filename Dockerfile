FROM easy4-core AS bc
RUN ls -lha /Easy4/Core/Publish

FROM mcr.microsoft.com/dotnet/sdk:3.1 AS build
WORKDIR /Easy4/Core/Publish
COPY --from=bc /Easy4/Core/Publish .
RUN ls -lha /Easy4/Core/Publish

# Copy csproj and restore as distinct layers
WORKDIR /Easy4/Api
COPY . .
# Restore nuget packages
WORKDIR /Easy4/Api/Source/Server
RUN dotnet restore

# Publish
WORKDIR /Easy4/Api/Source/Server/Light.Easy.Web.EPM.Api
RUN dotnet publish -c release -o /app --no-restore

# Final stage/image
FROM mcr.microsoft.com/dotnet/aspnet:3.1
WORKDIR /app
COPY --from=build /app ./
ENTRYPOINT ["dotnet", "Light.Easy.Web.EPM.Api.dll"]
