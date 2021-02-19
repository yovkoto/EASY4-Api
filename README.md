# Easy4.Api

## Docker
### Prerequisites
``dotnet dev-certs https -ep %USERPROFILE%\.aspnet\https\aspnetapp.pfx -p testPass``
``dotnet dev-certs https --trust``
---
### Building
```docker build --no-cache -t easy4-api .```
---
### Running
```docker run -it easy4-api sh```
---
### Start redis server for testing purposes in Docker
- Run ```docker run --name some-redis -it --rm redis redis-server --appendonly yes```
- Click the cli button on Docker UI
```
SET mykey "Hello"
EXPIRE mykey 10
TTL mykey
(integer) -2
GET mykey
```
---