# Docker strongswan client

`docker build -t strongswan-client .`

```
docker run --rm -it `
 --name strongswan-client `
 --cap-add=NET_ADMIN `
 --cap-add=NET_RAW `
 --device /dev/net/tun `
 strongswan-client
 ```
