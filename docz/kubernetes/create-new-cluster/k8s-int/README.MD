# Procedure of Kubernetes Cluster creation.

## I. Kubernetes creation 

1. Create a new Azure resource group that will hold the kubernetes resources (k8s-int)
    
    1.1 Pick region for the Germany West Central

2. Create a virtual network in k8s-int group.

    2.1 Address spaces: individual address spaces foreach subnet + 1 gateway subnet with 10.0.0.0/24

    2.2 Create Subnet: k8s-int-node-subnet 10.245.25.0/24 -> allowing us 251 nodes used for nodes

    2.3 Create Subnet: k8s-int-pod-subnet 10.244.0.0/16 -> allowing us 65531 pods used for pods

    2.4 Create Subnet: epos-int-subnet 10.133.46.128/25 -> allowing us 10.133.46.128 - 10.133.46.255 (123 + 5 Azure reserved addresses) for epos vpn

    2.5 Create Gateway Subnet: 10.0.0.0/24

3. Create kubernetes cluster with name k8s-int 

    3.1 Connect to your azure account:

    `az login --use-device-code`

    3.2 Set the default subscription to INT:

    `az account set --subscription S_easy4INT`

    3.3 Edit the quotas and increase them for S_easy4INT for Compute/Standard B2ms Family vCPUs

    3.4 Create the actual kubernetes cluster:

    ```
    az aks create `
    --resource-group k8s-int `
    --location germanywestcentral `
    --name k8s-int `
    --node-count 1 `
    --attach-acr lightds `
    --network-plugin azure `
    --network-policy azure `
    --node-vm-size Standard_B2ms `
    --service-cidr 10.146.11.0/24 `
    --dns-service-ip 10.146.11.10 `
    --vnet-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-node-subnet `
    --pod-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-pod-subnet
    ```

    3.5 Add user mode node pool:

    ```
    az aks nodepool add `
    --resource-group k8s-int `
    --cluster-name k8s-int `
    --name usrnodepool `
    --mode User `
    --max-pods 110 `
    --node-count 3 `
    --os-type Linux `
    --node-vm-size Standard_A2m_v2 `
    --vnet-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-node-subnet `
    --pod-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-pod-subnet
    ```

    3.5.1 Add mongo user mode node pool:
     ```
    az aks nodepool add `
    --resource-group k8s-int `
    --zones 1 2 3 `
    --cluster-name k8s-int `
    --name mongo3 `
    --mode User `
    --max-pods 110 `
    --node-count 3 `
    --labels 'node=mongo' `
    --node-taints "node=mongo:NoExecute" `
    --os-type Linux `
    --node-vm-size Standard_B2ms `
    --vnet-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-node-subnet `
    --pod-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-pod-subnet `
    --linux-os-config ./linuxosconfig.json
    ```

    3.6 Add epos user mode node pool:
    
    ```
    az aks nodepool add `
    --resource-group k8s-int `
    --cluster-name k8s-int `
    --name eposnodepool `
    --mode User `
    --max-pods 110 `
    --labels 'node=epos' `
    --node-taints "node=epos:NoExecute" `
    --node-count 1 `
    --os-type Linux `
    --node-vm-size Standard_B2ms `
    --vnet-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-node-subnet `
    --pod-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/epos-int-subnet
    ```

     3.7 Add io user mode node pool:
    
    ```
    az aks nodepool add `
    --resource-group k8s-int `
    --cluster-name k8s-int `
    --name ionodepool `
    --mode User `
    --max-pods 110 `
    --labels 'node=io' `
    --node-taints "node=io:NoExecute" `
    --node-count 1 `
    --os-type Linux `
    --node-vm-size Standard_B2ms `
    --vnet-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/vpn-sms-sub `
    --pod-subnet-id /subscriptions/1f0830d8-c45b-4cca-94e2-ca5206a140b8/resourceGroups/k8s-int/providers/Microsoft.Network/virtualNetworks/k8s-int-vnet/subnets/k8s-int-pod-subnet
    ```

4. Connect to the kubernetes cluster:

    `az aks get-credentials --resource-group k8s-int --name k8s-int`

    `k config use-context k8s-int`

5. Create namespaces

    `k create namespace easy4`
    
    *Set default namespace of current context to easy4*

    `k config set-context --current --namespace=easy4`

6. Create a new storage account: `k8sint` (Located in Germany West Central -> S_easy4INT) add role assigment Contributor to Managed Identity: k8s-int 

## II. Kubernetes resources creation (secrets / statefulsets / volumes)

   1. Create the StorageClass for static data:

        `k apply -f D:\prj_data\easy4\k8s-int\static-data-int-sc.yaml`
   
   2. Create the static-data Persistant Volume Claim using the static-data storage class:

        `k apply -f D:\prj_data\easy4\k8s-int\static-data-int-pvc.yaml`

   3. Copy the configs to the static-data pvc via program: Azure Storage Explorer

   4. Create the int ssl cert via secret:
        
        `k apply -f D:\prj_data\easy4\k8s-int\secretssl.yaml`
    
   5. Create the int secrets:
    
        `k apply -f D:\prj_data\easy4\k8s-int\easy4-test-secrets.yaml`

   6. Create the redis service:

        `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\redis-deployment.yaml`

   7. Create the mongo service:

        *Its created via separate service because in its definition contain the storage account name!*

        `k apply -f D:\prj_data\easy4\k8s-int\mongo-db-int-sc.yaml`

        `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\mongodb-deployment.yaml`        

   8. Create easy4-microservices:
        
        ```
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-am-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-gateway-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-ds-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-epm-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-io-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-log-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-osf-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-store-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-epos-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-storage-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-cron-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-cable-deployment.yaml
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-otelo-deployment.yaml
        
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-dsl-deployment.yaml
         
        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-vf-deployment.yaml

        k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\easy4-tivano-deployment.yaml
        
        ```

   9.  Create sso resources:

        `k apply -f D:\AzureDevOps\Easy3\Easy3.Sso\deploy-test.yaml`

   10. Create ingress loadbalancer resource:

       
        `helm repo add ingress-nginx https://kubernetes.github.io/ingress-nginx`

        `helm repo update`

        `helm upgrade --set controller.watchIngressWithoutClass=true nginx-ingress ingress-nginx/        ingress-nginx --set=image.tag=1.0.0`

        `helm upgrade --install nginx-ingress ingress-nginx/ingress-nginx      --namespace easy4   --set controller.wildcardTLS.secret=easy4/easy4-cert    --set controller.defaultTLS.secret=easy4/easy4-cert  --set controller.service.externalTrafficPolicy=Local  --set controller.replicaCount=2  --set controller.customTemplate.configMapName="nginx-ingress-ingress-nginx-controller"  --set controller.customTemplate.configMapKey="custom-ingress-template"  --set controller.nodeSelector."beta\.kubernetes\.io/os"=linux      --set defaultBackend.nodeSelector."beta\.kubernetes\.io/os"=linux      --set controller.admissionWebhooks.patch.nodeSelector."beta\.kubernetes\.io/os"=linux --version 4.0.19 # --dry-run --debug`

        `k get svc -o wide -w nginx-ingress-ingress-nginx-controller`
        
        `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\ingress-deployment.yaml`

        **Go to network security group edit the rule for ports 80,443 => 443 only**

   11. Create Temo app:

          `k apply -f D:\prj_data\easy4\k8s-int\temo-test-secrets.yml`
          
          `k apply -f D:\AzureDevOps\TeMo\TeMo\modules\temo-web\src\main\docker\deploy-test.yaml`
   
   12. Create Pdf Analiser

          `k apply -f D:\AzureDevOps\Easy4\PdfAnalyser\Otelo\deploy-test.yaml`

   13. Create Cronjobs: TODO
   
   14. Create easy4-ui TODO

   15. Create easy4-bo TODO

   16. Create Logging resources: [Go to Readme for Logging](https://dev.azure.com/lightds/Easy4/_git/Logging?anchor=logging-infrastructure)

