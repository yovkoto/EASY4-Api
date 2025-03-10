# This is used to deploy once on production only the Vodafone Kubernetes SFTP Server

It will be used from vodafone to connect and download + delete files from us.

## Create (Build) docker image

`docker build -t lightdsstage.azurecr.io/vf-sftp:latest -f .\Dockerfile .`

`docker push lightdsstage.azurecr.io/vf-sftp:latest`

## Host in kubernetes stage

`k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\vf-sftp\sftp-deployment.yaml`
