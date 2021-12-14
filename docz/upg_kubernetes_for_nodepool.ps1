az login

# List subscriptions
az account subscription list

# Change subscription to easy4PROD
az account set --subscription "AA_easy4INT"

$env:RESOURCE_GROUP="GermanyResourceGroup"
$env:CLUSTER_NAME="k8s-test"

# Create new pool with 2 nodes
az aks nodepool add --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --node-vm-size Standard_B2_ms --name nodepool1 --node-count 2

# Get node names
kubectl get nodes -o wide

# Drain all services from first nodepool
kubectl drain aks-nodepool-13160437-vmss000000
kubectl drain aks-nodepool-13160437-vmss000001

# Get upgrades available
az aks get-upgrades --resource-group $env:RESOURCE_GROUP --name $env:CLUSTER_NAME

# Upgrade only the control-plane-only
az aks upgrade --resource-group $env:RESOURCE_GROUP --name $env:CLUSTER_NAME --kubernetes-version 1.17.9 --control-plane-only

# Upg the nodepool with name nodepool 
az aks nodepool upgrade --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --kubernetes-version 1.17.9 --name nodepool
 
# Uncordon all nodes in upgraded node => MARK THEM AS SCHEDULABLE
kubectl uncordon node/aks-nodepool-13160437-vmss000000
kubectl uncordon node/aks-nodepool-13160437-vmss000001

# Drain all nodes in the other nodepool
kubectl drain aks-nodepool1-13160437-vmss000000
kubectl drain aks-nodepool1-13160437-vmss000001

# But be aware that you need at least one node pool in the status of System, otherwise you won’t be able to delete the other one.
az aks nodepool update --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --name nodepool --mode System 

# Delete node pool
az aks nodepool delete --resource-group $env:RESOURCE_GROUP --cluster-name $env:CLUSTER_NAME --name nodepool1