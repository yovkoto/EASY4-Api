# Running io with sms vpn localy

* In DockerDekstop we need to edit the network settings: *

```
{
  "builder": {
    "gc": {
      "defaultKeepStorage": "20GB",
      "enabled": true
    }
  },
  "default-address-pools": [
    {
      "base": "172.21.0.0/12",
      "size": 24
    }
  ],
  "experimental": false
}
```

```
cd D:\AzureDevOps\Easy4\Api\Source\Server\Web\Io\Light.Easy.Web.IO.Api
docker build --build-arg BuildPathSuffix=./bin/Debug/net8.0 -t easy4-io:local -f Dockerfile .

cd D:\AzureDevOps\Easy4\Api\Source\Server
docker compose -f docker-compose.local.yml -p easy4-dev up --build
docker compose -f docker-compose.local.yml -p easy4-dev up --build easy4-io
```

`docker compose -f docker-compose.local.yml -p easy4-dev up --build easy4-io`