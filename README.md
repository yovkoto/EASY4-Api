# Easy4.Api

## Prerequisites
``dotnet dev-certs https -ep %USERPROFILE%\.aspnet\https\aspnetapp.pfx -p testPass``
``dotnet dev-certs https --trust``
---
## Building
```docker build --no-cache -t easy4-api .```

---
## Running
```docker run -it easy4-api sh```

---
