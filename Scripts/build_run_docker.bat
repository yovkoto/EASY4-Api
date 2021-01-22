pushd D:\AzureDevOps\Easy4\Core
docker build --no-cache -t easy4-core .
popd

pushd D:\AzureDevOps\Easy4\Core
docker run -it easy4-core sh
popd

-------------------------------------------------------

pushd D:\AzureDevOps\Easy4\Api
docker build --no-cache -t easy4-api .
popd

pushd D:\AzureDevOps\Easy4\Api
docker run -it easy4-api sh
popd