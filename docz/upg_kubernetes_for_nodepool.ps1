az extension add --name aks-preview

az extension update --name aks-preview



az login

# List subscriptions
az account subscription list

# Change subscription to easy4PROD
az account set --subscription "S_easy4INT"

$env:RESOURCE_GROUP="GermanyResourceGroup"
$env:CLUSTER_NAME="k8s-test"

az aks get-versions --location germanywestcentral --output table

az aks show --resource-group $env:RESOURCE_GROUP --name $env:CLUSTER_NAME

# Needed because new version of kubernetes not compatible with our nginx load balancer (controller)
helm repo add ingress-nginx https://kubernetes.github.io/ingress-nginx
helm repo update
helm upgrade --set controller.watchIngressWithoutClass=true nginx-ingress ingress-nginx/ingress-nginx --set=image.tag=1.0.0

# Get upgrades available
az aks get-upgrades --resource-group $env:RESOURCE_GROUP --name $env:CLUSTER_NAME

# Upgrade only the control-plane-only
az aks upgrade --resource-group $env:RESOURCE_GROUP --name $env:CLUSTER_NAME --kubernetes-version 1.24.6 --control-plane-only

# Create new pool with 2 nodes
az aks nodepool add --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --node-vm-size standard_b2ms --name nodepool2 --mode System --node-count 2 --kubernetes-version 1.24.6 --zones 1 2 3

# Get node names
kubectl get nodes -o wide

# Drain all services from first nodepool
kubectl drain aks-nodepool-84101978-vmss000002 aks-nodepool-84101978-vmss000003 --ignore-daemonsets  --delete-emptydir-data

# Upg the nodepool with name nodepool (we can upgrade one minor ver at a time + we cannot downgrade) 
az aks nodepool upgrade --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --kubernetes-version 1.23.8 --name nodepool
az aks nodepool upgrade --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --kubernetes-version 1.24.6 --name nodepool
 
# Uncordon all nodes in upgraded node => MARK THEM AS SCHEDULABLE
kubectl uncordon node/aks-nodepool-84101978-vmss000002 node/aks-nodepool-84101978-vmss000003

# Drain all nodes in the other nodepool
kubectl drain node/aks-nodepool2-40671875-vmss000000 node/aks-nodepool2-40671875-vmss000001 --delete-emptydir-data --ignore-daemonsets

# But be aware that you need at least one node pool in the status of System, otherwise you won’t be able to delete the other one.
az aks nodepool update --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --name nodepool1 --mode System 

# Delete node pool
az aks nodepool delete --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --name nodepool2