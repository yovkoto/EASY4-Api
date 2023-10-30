# Procedure of Kubernetes Cluster creation.

## I. Kubernetes creation 

1. Create a new Azure resource group that will hold the kubernetes resources (k8s-prod2)
    
    1.1 Pick region for the Europe West

2. Create a virtual network in k8s-prod2 group.

    2.1 Address spaces: individual address spaces foreach subnet + 1 gateway subnet with 10.0.0.0/24

    2.2 Create Subnet: k8s-prod2-node-subnet 10.245.25.0/24 -> allowing us 251 nodes used for nodes

    2.3 Create Subnet: k8s-prod2-pod-subnet 10.244.0.0/16 -> allowing us 65531 pods used for pods

    2.4 Create Subnet: epos-prod2-subnet 10.133.46.0/25 -> allowing us 10.133.46.0 - 10.133.46.127 (123 + 5 Azure reserved addresses) for epos vpn

    2.5 Create Gateway Subnet: 10.0.0.0/24

3. Create kubernetes cluster with name k8s-prod2 

    3.1 Connect to your azure account:

    `az login --use-device-code`

    3.2 Set the default subscription to Prod:

    `az account set --subscription S_easy4PROD`

    3.3 Edit the quotas and increase them for S_easy4PROD for Compute/Standard DSv5 Family vCPUs

    3.4 Create the actual kubernetes cluster:

    ```
    az aks create `
    --resource-group k8s-prod2 `
    --location westeurope `
    --zones 1 2 3 `
    --name k8s-prod2 `
    --node-count 3 `
    --attach-acr lightdsprod `
    --network-plugin azure `
    --network-policy azure `
    --node-vm-size Standard_D2s_v5 `
    --service-cidr 10.246.11.0/24 `
    --dns-service-ip 10.246.11.10 `
    --vnet-subnet-id /subscriptions/c402f6fb-78f7-4fa5-982c-4a68a2e20c10/resourceGroups/k8s-prod2/providers/Microsoft.Network/virtualNetworks/k8s-prod2-vnet/subnets/k8s-prod2-node-subnet `
    --pod-subnet-id /subscriptions/c402f6fb-78f7-4fa5-982c-4a68a2e20c10/resourceGroups/k8s-prod2/providers/Microsoft.Network/virtualNetworks/k8s-prod2-vnet/subnets/k8s-prod2-pod-subnet
    ```

    3.5 Add user mode node pool:

    ```
    az aks nodepool add `
    --resource-group k8s-prod2 `
    --zones 1 2 3 `
    --cluster-name k8s-prod2 `
    --name usrnodepool `
    --mode User `
    --max-pods 110 `
    --node-count 3 `
    --os-type Linux `
    --node-vm-size Standard_D2s_v5 `
    --vnet-subnet-id /subscriptions/c402f6fb-78f7-4fa5-982c-4a68a2e20c10/resourceGroups/k8s-prod2/providers/Microsoft.Network/virtualNetworks/k8s-prod2-vnet/subnets/k8s-prod2-node-subnet `
    --pod-subnet-id /subscriptions/c402f6fb-78f7-4fa5-982c-4a68a2e20c10/resourceGroups/k8s-prod2/providers/Microsoft.Network/virtualNetworks/k8s-prod2-vnet/subnets/k8s-prod2-pod-subnet
    ```

    3.6 Add epos user mode node pool:
    
    ```
    az aks nodepool add `
    --resource-group k8s-prod2 `
    --cluster-name k8s-prod2 `
    --name eposnodepool `
    --mode User `
    --max-pods 110 `
    --labels 'node=epos' `
    --node-taints "node=epos:NoExecute" `
    --node-count 1 `
    --os-type Linux `
    --node-vm-size Standard_B2ms `
    --vnet-subnet-id /subscriptions/c402f6fb-78f7-4fa5-982c-4a68a2e20c10/resourceGroups/k8s-prod2/providers/Microsoft.Network/virtualNetworks/k8s-prod2-vnet/subnets/k8s-prod2-node-subnet `
    --pod-subnet-id /subscriptions/c402f6fb-78f7-4fa5-982c-4a68a2e20c10/resourceGroups/k8s-prod2/providers/Microsoft.Network/virtualNetworks/k8s-prod2-vnet/subnets/epos-prod2-subnet
    ```

4. Connect to the kubernetes cluster:

    `az aks get-credentials --resource-group k8s-prod2 --name k8s-prod2`

    `k config use-context k8s-prod2`

5. Create namespaces

    `k create namespace easy4-log`

    `k create namespace prometheus`

    `k create namespace easy4`
    
    *Set default namespace of current context to easy4*

    `k config set-context --current --namespace=easy4`

6. Create a new storage account: `k8sprod2` (Located in West Europe -> S_easy4PROD) add role assigment Contributor to Managed Identity: k8s-prod2 

## II. Kubernetes resources creation (secrets / statefulsets / volumes)

   1. Create the StorageClass for static data:

        `k apply -f D:\prj_data\easy4\k8s-prod2\static-data-prod-sc.yaml`
   
   2. Create the static-data Persistant Volume Claim using the static-data storage class:

        `k apply -f D:\prj_data\easy4\k8s-prod2\static-data-prod-pvc.yaml`

   3. Copy the configs to the static-data pvc via program: Azure Storage Explorer

   4. Create the prod ssl cert via secret:
        
        `k apply -f D:\prj_data\easy4\k8s-prod2\secretssl-prod.yaml`
    
   5. Create the prod secrets:
    
        `k apply -f D:\prj_data\easy4\k8s-prod2\secrets_prod.yaml`

   6. Create the redis service: *BUT NOT NEEDED FOR PROD!*

        `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\redis-deployment.yaml`

   7. Create the mongo service:

        *Its created via separate service because in its definition contain the storage account name!*

        `k apply -f D:\prj_data\easy4\k8s-prod2\mongo-db-prod-sc.yaml`

        `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\mongodb-deployment.yaml`

   8. Create vodafone sftp service:

        `k apply -f D:\prj_data\easy4\k8s-prod2\easy4-prod-sftp-secrets.yaml`

        `k apply -f D:\prj_data\easy4\k8s-prod2\vodafone-sftp-prod-sc.yaml`

        `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\sftp-deployment.yaml`

   9. Add to the keyvault on prod via its Access Policies -> k8s-prod2-agentpool to Get,List secrets (Only for Prod clusters)
    
        *Also set the setting for the: KeyVault:Name and KeyVault:AzureADManagedIdentityClientId=client id of k8s-prod2-agentpool (Managed Identity)* in shared/appsettings.Shared.json
        

   10. Create easy4-microservices:
        
        ```
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-am-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-gateway-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-digitalSigner-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-epm-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-io-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-log-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-osf-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-store-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-epos-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-storage-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-cron-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-cable-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-otelo-deployment.yaml
        
        # k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-dsl-deployment.yaml
         
        # k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-vf-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\easy4-tivano-deployment.yaml
        
        ```

   11. Create sso resources:

        `k apply -f D:\prj_data\easy4\k8s-prod2\easy4-sso-deploy-prod.yaml`

        *TODO after switch is copy paste the easy4-sso-deploy-prod.yaml => deploy-prod.yaml and use it:*

        `k apply -f D:\AzureDevOps\Easy3\Easy3.Sso\deploy-prod.yaml`

   12. Create ingress loadbalancer resource:

       
        `helm repo add ingress-nginx https://kubernetes.github.io/ingress-nginx`

        `helm repo update`

        `helm upgrade --set controller.watchIngressWithoutClass=true nginx-ingress ingress-nginx/        ingress-nginx --set=image.tag=1.0.0`

        `helm upgrade --install nginx-ingress ingress-nginx/ingress-nginx      --namespace easy4   --set controller.wildcardTLS.secret=easy4/easy4-cert    --set controller.defaultTLS.secret=easy4/easy4-cert  --set controller.service.externalTrafficPolicy=Local  --set controller.replicaCount=2      --set controller.nodeSelector."beta\.kubernetes\.io/os"=linux      --set defaultBackend.nodeSelector."beta\.kubernetes\.io/os"=linux      --set controller.admissionWebhooks.patch.nodeSelector."beta\.kubernetes\.io/os"=linux --version 4.0.19 # --dry-run --debug`

        `k get svc -o wide -w nginx-ingress-ingress-nginx-controller`
        
        `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-prod\ingress-deployment.yaml`

   13. Create Temo app:

          `k apply -f D:\prj_data\easy4\k8s-prod2\temo-prod-secrets.yml`
          
          `k apply -f D:\AzureDevOps\TeMo\TeMo\modules\temo-web\src\main\docker\deploy-prod.yaml`

   14. Create Pdf Analiser

          `k apply -f D:\AzureDevOps\Easy4\PdfAnalyser\Otelo\deploy-prod.yaml`

   15. Create Cronjobs: TODO
   
   16. Create easy4-ui TODO

   17. Create easy4-bo TODO

   18. Create Logging resources:

          ```
          pushd D:\AzureDevOps\Easy4

          pushd Logging

          k create secret generic easy4-log-secrets --from-literal=ELASTIC_PASSWORD="!!As23456" --namespace easy4-log

          k apply -f D:\prj_data\easy4\k8s-prod2\elasticsearch-data-sc.yaml
               
          k apply -f D:\AzureDevOps\Easy4\Logging\elasticsearch-pv-claim.yaml

          k create secret generic elastic-certificates --from-file=./elastic_certs_test/elastic-certificates.p12 -n easy4-log

          k create secret generic elastic-ca-chain --from-file=./elastic_certs_test/elastic-ca-chain.pem -n easy4-log

          k create secret generic elastic-certificate-pem --from-file=./elastic_certs_test/elastic-certificate.pem -n easy4-log

          k create secret generic elastic-certificate-crt --from-file=./elastic_certs_test/elastic-certificate.crt -n easy4-log

          k apply --namespace easy4-log -f elasticsearch-ss.yaml # Logging database
          k apply --namespace easy4-log -f logstash-deployment.yaml # Logging aggregator
          k apply --namespace easy4-log -f kibana-deployment.yaml # Logging visualization (Charts etc)
          ```

   18. Create Monitoring resources:

          ```
          helm repo add prometheus-community https://prometheus-community.github.io/helm-charts
          helm repo update
               helm upgrade --install -f prom-config/values.yaml prometheus prometheus-community/kube-prometheus-stack --namespace prometheus --set prometheusOperator.admissionWebhooks.enabled=false --set prometheusOperator.admissionWebhooks.patch.enabled=false --set prometheusOperator.tlsProxy.enabled=false

          # Proxy to msteams chat with created webhook url
          helm repo add prometheus-msteams https://prometheus-msteams.github.io/prometheus-msteams/
          helm repo update

          helm upgrade --install prometheus-msteams --namespace prometheus prometheus-msteams/prometheus-msteams --set "connectors[0].alertmanager=https://lightds.webhook.office.com/webhookb2/4c556f34-947a-4051-8886-13368faa7c7c@4783230a-d7e3-47b1-815e-81e25fa34ff5/IncomingWebhook/b0f81d288be0468d94d31e9205321b26/9c3d9b8d-f781-467e-ae55-98af5405d188"
          ```

