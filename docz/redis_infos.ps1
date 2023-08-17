# Notice: before going any deeper u can use direct http / https to invoke the methods for
# Read / Delete of a redis key or a redis hashset (Dictionary) 
# swagger / fiddler => via CacheController or CacheHashController (/Cache or /CacheHash)

# Notice: on INT we have swagger on Prod is not enabled.

k config use-context k8s-test # Redis is part of the kubernetes as a 1 instance app

# Fast check via PS
k exec -it redis-0 -- redis-cli keys *

# Export key to json file (currentDirectory/global.json) 
# to examine with pritty print --raw
k exec -it redis-0 -- redis-cli --raw get tivano:global > global.json

# Use separate client to connect to redis via port forwarding the traffic
k get svc # Check what is the port of redis service ussaly its: 6379
k port-forward svc/redis 6379:6379

# Connect to localhost:6379 => u will be connected with redis on INT but use also password if any

-------------------------------------------------------------
k config use-context k8s-prod # Redis is separate Azure Service 

# Go to Azure Portal -> Search for Azure Cache For Redis (on Top) 
# => Select it => Scroll down to "Private Endpoint"
# => Select the private endpoint => Click "Enable public network access"
# After we done => "Disable public network access"

# Start your local => Docker Desktop

# Start powershell / terminal

# Download the ca cert used by all Azure Redis cache instances
curl -o BaltimoreCyberTrustRoot.crt.pem https://www.digicert.com/CACerts/BaltimoreCyberTrustRoot.crt.pem

# Run a redis-cli via your local docker to connect to 
# the Redis Server via TLS secure connection via --tls --cacert args
# Also access key specify at the end for Prod
docker run -it --rm -v ${PWD}/BaltimoreCyberTrustRoot.crt.pem:/certs/BaltimoreCyberTrustRoot.crt.pem redis redis-cli -h e4-prod.redis.cache.windows.net -p 6380 --tls --cacert /certs/BaltimoreCyberTrustRoot.crt.pem --insecure -a JTDdRUk1roDjdbZIt1relPl82Vh0cApk4AzCaOslQKg=

keys *
