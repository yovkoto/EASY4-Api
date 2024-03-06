# Build Source Code
cd D:\AzureDevOps\Easy4\Api\

git checkout bugfixProd/StoreMsFixRegistration

cd .\Source\Server

dotnet build -c Release Light.Easy.sln /p:AssemblyVersion=1.0.1

# Create an Docker Image of specific microservicce and push to Azure Container Registry (ACR)
cd .\Web\Store\Light.Easy.Web.Store

docker build --build-arg="BuildPathSuffix=./bin/Release/netcoreapp3.1" -t lightdsprod.azurecr.io/easy4-store:hotfixed .

docker login -u lightdsprod -p MYFACKINGPASSWORD lightdsprod.azurecr.io

docker push lightdsprod.azurecr.io/easy4-store:hotfixed

# Tell kubernetes on prod to use our new hotfixed image of the microservice
k config use-context k8s-prod
k set image statefulset/easy4-store easy4-store=lightdsprod.azurecr.io/easy4-store:hotfixed
