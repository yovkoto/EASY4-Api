# Running on localhost docker

*Delete all in docker including the local epos image*

`cd D:\AzureDevOps\Easy4\Api\Source\Server\`
 
`dotnet build -c Debug Light.Easy.sln`
 
`docker-compose -f docker-compose.local.yml -p easy4-dev build`
 
`docker-compose -f docker-compose.local.yml -p easy4-dev up`