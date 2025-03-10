# Deploy mongodb cluster (shards) + Replicaset + Percona MongoDB Operator in AKS

## Deployment

### Prereq:
REF: https://learn.microsoft.com/en-us/azure/aks/mongodb-overview

```
$env:MY_LOCATION="germanywestcentral"
$env:MY_RESOURCE_GROUP_NAME="k8s-int"
$env:MY_RESOURCE_GROUP_NAME2="GermanyResourceGroup"
$env:MY_ACR_REGISTRY="lightds"
$env:MY_IDENTITY_NAME="mongo-identity-int"
$env:MY_KEYVAULT_NAME="easykeyvint"
$env:MY_CLUSTER_NAME="k8s-int"
$env:SERVICE_ACCOUNT_NAME="mongodb"
$env:SERVICE_ACCOUNT_NAMESPACE="db"
$env:AKS_MONGODB_NAMESPACE="db"
$env:AKS_MONGODB_SECRETS_NAME="cluster-aks-mongodb-secrets"
$env:AKS_MONGODB_CLUSTER_NAME="cluster-aks-mongodb"
$env:AKS_MONGODB_SECRETS_ENCRYPTION_KEY="cluster-aks-mongodb-secrets-mongodb-encryption-key"
$env:AKS_AZURE_SECRETS_NAME="cluster-aks-azure-secrets"
$env:AKS_MONGODB_BACKUP_STORAGE_ACCOUNT_NAME="k8sint"
$env:AKS_MONGODB_BACKUP_STORAGE_CONTAINER_NAME="mongodb-backups"
```


### Configure a workload identity

Create a namespace for the MongoDB cluster by using the k create namespace command:

```
k create namespace $env:AKS_MONGODB_NAMESPACE --dry-run=client --output yaml | k apply -f -

k config set-context --current --namespace=$env:AKS_MONGODB_NAMESPACE
```

Create an identity to access secrets in Azure Key Vault:

```
az identity create --name $env:MY_IDENTITY_NAME --resource-group $env:MY_RESOURCE_GROUP_NAME --output table
$env:MY_IDENTITY_NAME_ID=$(az identity show --name $env:MY_IDENTITY_NAME -g $env:MY_RESOURCE_GROUP_NAME --query id -o tsv)

$env:MY_IDENTITY_NAME_PRINCIPAL_ID=$(az identity show --name $env:MY_IDENTITY_NAME -g $env:MY_RESOURCE_GROUP_NAME --query principalId -o tsv)

$env:MY_IDENTITY_NAME_CLIENT_ID=$(az identity show --name $env:MY_IDENTITY_NAME -g $env:MY_RESOURCE_GROUP_NAME --query clientId -o tsv)
```

Get keyvault id and url:

```
$env:KEYVAULTID=$(az keyvault show --name $env:MY_KEYVAULT_NAME --query "id" --output tsv)
$env:KEYVAULTURL=$(az keyvault show --name $env:MY_KEYVAULT_NAME --query "properties.vaultUri" --output tsv)
```

Get ACR Id:

```
$env:MY_ACR_REGISTRY_ID=$(az acr show --name $env:MY_ACR_REGISTRY --resource-group $env:MY_RESOURCE_GROUP_NAME2 --query id -o tsv)
```

Get storage account for backups:

```
$env:AKS_MONGODB_BACKUP_STORAGE_ACCOUNT_KEY=$(az storage account keys list --account-name $env:AKS_MONGODB_BACKUP_STORAGE_ACCOUNT_NAME --query "[0].value" -o tsv)

az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name AZURE-STORAGE-ACCOUNT-KEY --value $env:AKS_MONGODB_BACKUP_STORAGE_ACCOUNT_KEY
```

### Upload Percona images to Azure Container Registry:

```
az acr import --name $env:MY_ACR_REGISTRY --source docker.io/percona/percona-server-mongodb:6.0 --image percona-server-mongodb:6.0

az acr import --name $env:MY_ACR_REGISTRY --source docker.io/percona/pmm-client:2.41.2 --image pmm-client:2.41.2

az acr import --name $env:MY_ACR_REGISTRY --source docker.io/percona/percona-backup-mongodb:2.4.1 --image percona-backup-mongodb:2.4.1

az acr import --name $env:MY_ACR_REGISTRY --source docker.io/percona/percona-server-mongodb-operator:1.16.1 --image percona-server-mongodb-operator:1.16.1
```

### Configure and deploy a MongoDB cluster on Azure Kubernetes Service (AKS):


Create a service account and configure a workload identity by using the k apply command:

```
$env:TENANT_ID=$(az account show --query tenantId -o tsv)
@"
apiVersion: v1
kind: ServiceAccount
metadata:
  annotations:
    azure.workload.identity/client-id: '$env:MY_IDENTITY_NAME_CLIENT_ID'
    azure.workload.identity/tenant-id: '$env:TENANT_ID'
  name: '$env:SERVICE_ACCOUNT_NAME'
  namespace: '$env:AKS_MONGODB_NAMESPACE'
"@| k apply -f - 
```

### Install External Secrets Operator

```
helm repo add external-secrets https://charts.external-secrets.io
helm repo update

helm upgrade --install external-secrets `
external-secrets/external-secrets `
--namespace $env:AKS_MONGODB_NAMESPACE `
--create-namespace `
--set installCRDs=true `
--wait
```

Generate a random password for the MongoDB cluster and store it in Azure Key Vault by using the az keyvault secret set command:

```
# MongoDB connection strings can contain special characters in the password, which need to be URL encoded. 

# This is because the connection string is a URI, and special characters can interfere with the URI structure.

# This function generates secrets of 32 characters using only alphanumeric characters.

generateRandomPasswordString() {
    cat /dev/urandom | LC_ALL=C tr -dc 'a-zA-Z0-9' | fold -w 32 | head -n 1
}
```

Create a MongoDB backup user and password secret to be used for any backup and restore operations:

```
az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-BACKUP-USER --value MONGODB_BACKUP_USER --output table

az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-BACKUP-PASSWORD --value "As2345Backup" --output table
```

Create a MongoDB database admin users and password secret for database administration:

```
az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-DATABASE-ADMIN-USER --value "mongoadm" --output table

az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-DATABASE-ADMIN-PASSWORD --value "As2345Admin" --output table

```

Create a MongoDB cluster administration user and admin secret for a cluster administration role that provides administration for more than one database:

```
az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-CLUSTER-ADMIN-USER --value "mongoadmin" --output table

az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-CLUSTER-ADMIN-PASSWORD --value "pepevu36" --output table
```

Create a MongoDB cluster monitoring user and admin secret for cluster monitoring:

```
az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-CLUSTER-MONITOR-USER --value MONGODB_CLUSTER_MONITOR_USER --output table

az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-CLUSTER-MONITOR-PASSWORD --value "As2345Monitor" --output table
```

Create a user and password secret for user administration:

```
az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-USER-ADMIN-USER --value MONGODB_USER_ADMIN_USER --output table

az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name MONGODB-USER-ADMIN-PASSWORD --value "As2345usradmin" --output table
```

Add AZURE-STORAGE-ACCOUNT-NAME to be used later for backups:

```
az keyvault secret set --vault-name $env:MY_KEYVAULT_NAME --name AZURE-STORAGE-ACCOUNT-NAME --value $env:AKS_MONGODB_BACKUP_STORAGE_ACCOUNT_NAME --output table
```

### Create secrets

Create a SecretStore resource to access the MongoDB passwords stored in your key vault by using the kubectl apply command:

```
@"
apiVersion: external-secrets.io/v1beta1
kind: SecretStore
metadata:
  name: azure-store
  namespace: '$env:AKS_MONGODB_NAMESPACE'
spec:
  provider:
    # provider type: azure keyvault
    azurekv:
      authType: WorkloadIdentity
      vaultUrl: '$env:KEYVAULTURL'
      serviceAccountRef:
        name: '$env:SERVICE_ACCOUNT_NAME'
"@ | k apply -f - 
```

Create an ExternalSecret resource by using the kubectl apply command. This resource creates a Kubernetes secret in the mongodb namespace with the MongoDB secrets stored in your key vault.

```
@"
apiVersion: external-secrets.io/v1beta1
kind: ExternalSecret
metadata:
  name: '$env:AKS_MONGODB_SECRETS_NAME'
  namespace: '$env:AKS_MONGODB_NAMESPACE'
spec:
  refreshInterval: 1h
  secretStoreRef:
    kind: SecretStore
    name: azure-store

  target:
    name: '$env:AKS_MONGODB_SECRETS_NAME'
    creationPolicy: Owner

  data:
    # name of the SECRET in the Azure key vault (no prefix is by default a SECRET)
    - secretKey: MONGODB_BACKUP_USER
      remoteRef:
        key: MONGODB-BACKUP-USER
    - secretKey: MONGODB_BACKUP_PASSWORD
      remoteRef:
        key: MONGODB-BACKUP-PASSWORD
    - secretKey: MONGODB_DATABASE_ADMIN_USER
      remoteRef:
        key: MONGODB-DATABASE-ADMIN-USER
    - secretKey: MONGODB_DATABASE_ADMIN_PASSWORD
      remoteRef:
        key: MONGODB-DATABASE-ADMIN-PASSWORD
    - secretKey: MONGODB_CLUSTER_ADMIN_USER
      remoteRef:
        key: MONGODB-CLUSTER-ADMIN-USER
    - secretKey: MONGODB_CLUSTER_ADMIN_PASSWORD
      remoteRef:
        key: MONGODB-CLUSTER-ADMIN-PASSWORD
    - secretKey: MONGODB_CLUSTER_MONITOR_USER
      remoteRef:
        key: MONGODB-CLUSTER-MONITOR-USER
    - secretKey: MONGODB_CLUSTER_MONITOR_PASSWORD
      remoteRef:
        key: MONGODB-CLUSTER-MONITOR-PASSWORD
    - secretKey: MONGODB_USER_ADMIN_USER
      remoteRef:
        key: MONGODB-USER-ADMIN-USER
    - secretKey: MONGODB_USER_ADMIN_PASSWORD
      remoteRef:
        key: MONGODB-USER-ADMIN-PASSWORD
"@ | k apply -f - 
```

Create an ExternalSecret resource by using the kubectl apply command. This resource creates a Kubernetes secret in the mongodb namespace for Azure Blob Storage secrets stored in your key vault.

```
@"
apiVersion: external-secrets.io/v1beta1
kind: ExternalSecret
metadata:
  name: '$env:AKS_AZURE_SECRETS_NAME'
  namespace: '$env:AKS_MONGODB_NAMESPACE'
spec:
  refreshInterval: 1h
  secretStoreRef:
    kind: SecretStore
    name: azure-store

  target:
    name: '$env:AKS_AZURE_SECRETS_NAME'
    creationPolicy: Owner

  data:
    # name of the SECRET in the Azure key vault (no prefix is by default a SECRET)
    - secretKey: AZURE_STORAGE_ACCOUNT_NAME
      remoteRef:
        key: AZURE-STORAGE-ACCOUNT-NAME
    - secretKey: AZURE_STORAGE_ACCOUNT_KEY
      remoteRef:
        key: AZURE-STORAGE-ACCOUNT-KEY
"@ | k apply -f -
```

Update existing kubernetes cluster with oidc provider:
 * if argument not found: --enable-oidc-issuer => first u need to upgrade the Az-CLI:

`az upgrade`

```
az aks update --resource-group $env:MY_RESOURCE_GROUP_NAME --name $env:MY_CLUSTER_NAME --enable-oidc-issuer
```

Get the OIDC issuer URL to use for the workload identity configuration, by using the az aks show command:

```
$env:OIDC_URL=$(az aks show --resource-group $env:MY_RESOURCE_GROUP_NAME --name $env:MY_CLUSTER_NAME --query oidcIssuerProfile.issuerUrl -o tsv)
```

Create a federated credential by using the az identity federated-credential create command:

```
az identity federated-credential create --name external-secret-operator --identity-name $env:MY_IDENTITY_NAME --resource-group $env:MY_RESOURCE_GROUP_NAME --issuer $env:OIDC_URL --subject "system:serviceaccount:${env:AKS_MONGODB_NAMESPACE}:$env:SERVICE_ACCOUNT_NAME" --output table
```

Give permission to the user-assigned identity to access the secret by using the az keyvault set-policy command:

```
az keyvault set-policy --name $env:MY_KEYVAULT_NAME --object-id $env:MY_IDENTITY_NAME_PRINCIPAL_ID --secret-permissions get --output table
```

### Install the Percona Operator and CRDs

The Percona Operator is typically distributed as a Kubernetes Deployment or Operator. You can deploy it by using a kubectl apply -f command with a manifest file. You can find the latest manifests in the Percona GitHub repository or the official documentation.

Deploy the Percona Operator and custom resource definitions (CRDs) by using the kubectl apply command:

```
k apply --server-side -f https://raw.githubusercontent.com/percona/percona-server-mongodb-operator/v1.16.0/deploy/bundle.yaml -n "$env:AKS_MONGODB_NAMESPACE"
```

### Deploy the MongoDB cluster

Create the storage class:

```
@"
apiVersion: storage.k8s.io/v1
kind: StorageClass
allowVolumeExpansion: true
metadata:
  name: mongodb-disk-lrs
parameters:
  skuName: StandardSSD_LRS
  fsType: xfs
provisioner: disk.csi.azure.com
reclaimPolicy: Retain
volumeBindingMode: WaitForFirstConsumer
"@ | k apply -f -
```

Deploy a MongoDB cluster with the Percona Operator. To help ensure high availability, the MongoDB cluster is deployed with a replica set, with sharding enabled, and in multiple availability zones. The MongoDB cluster is deployed with a backup solution that stores the backups in an Azure Blob Storage account.

The script deploys a MongoDB cluster with the following configuration:

```
@"
apiVersion: psmdb.percona.com/v1
kind: PerconaServerMongoDB
metadata:
  name: $env:AKS_MONGODB_CLUSTER_NAME
  namespace: $env:AKS_MONGODB_NAMESPACE
  finalizers:
    - delete-psmdb-pods-in-order
spec:
  crVersion: 1.16.0
  image: '$env:MY_ACR_REGISTRY.azurecr.io/percona-server-mongodb:6.0'
  imagePullPolicy: Always
  updateStrategy: SmartUpdate
  upgradeOptions:
    versionServiceEndpoint: https://check.percona.com
    apply: disabled
    schedule: '0 2 * * *'
    setFCV: false
  secrets:
    users: '$env:AKS_MONGODB_SECRETS_NAME'
    encryptionKey: '$env:AKS_MONGODB_SECRETS_ENCRYPTION_KEY'
  pmm:
    enabled: false
    image: '$env:MY_ACR_REGISTRY.azurecr.io/pmm-client:2.41.2'
    serverHost: monitoring-service
  replsets:
    - name: rs0
      # podSecurityContext:
      #   runAsUser: 1002
      #   runAsGroup: 1002
      #   sysctls:
      #     - name: vm.max_map_count
      #       value: "1677720"
      size: 3
      # sidecars:
      #   - image: percona/mongodb_exporter:0.39
      #     env:
      #     - name: EXPORTER_USER
      #       valueFrom:
      #         secretKeyRef:
      #           name: internal-mongodb-users
      #           key: MONGODB_DATABASE_ADMIN_USER
      #     - name: EXPORTER_PASS
      #       valueFrom:
      #         secretKeyRef:
      #           name: internal-mongodb-users
      #           key: MONGODB_DATABASE_ADMIN_PASSWORD
      #     - name: POD_NAME
      #       valueFrom:
      #         fieldRef:
      #           apiVersion: v1
      #           fieldPath: metadata.name
      #     - name: MONGODB_URI
      #       value: "mongodb://$(EXPORTER_USER):$(EXPORTER_PASS)@$(POD_NAME)"
      #     args: ["--discovering-mode", "--compatible-mode", "--collect-all", "--log.level=debug", "--mongodb.uri=$(MONGODB_URI)"]
      #     name: metrics
      nodeSelector: 
        node: "mongo"
      tolerations:
        - key: "node"
          operator: "Equal"
          value: "mongo"
          effect: "NoExecute"
      affinity:
        antiAffinityTopologyKey: 'failure-domain.beta.kubernetes.io/zone'
      podDisruptionBudget:
        maxUnavailable: 1
      expose:
        enabled: false
        exposeType: ClusterIP
      # resources:
      #   limits:
      #     cpu: '300m'
      #     memory: '0.5G'
      #   requests:
      #     cpu: '300m'
      #     memory: '0.5G'
      volumeSpec:
        persistentVolumeClaim:
          storageClassName: mongodb-disk-lrs
          accessModes: ['ReadWriteOnce']
          resources:
            requests:
              storage: 4Gi
      nonvoting:
        nodeSelector: 
          node: "mongo"
        tolerations:
        - key: "node"
          operator: "Equal"
          value: "mongo"
          effect: "NoExecute"
        enabled: false
        size: 3
        affinity:
          antiAffinityTopologyKey: 'failure-domain.beta.kubernetes.io/zone'
        podDisruptionBudget:
          maxUnavailable: 1
        # resources:
        #   limits:
        #     cpu: '300m'
        #     memory: '0.5G'
        #   requests:
        #     cpu: '300m'
        #     memory: '0.5G'
        volumeSpec:
          persistentVolumeClaim:
            storageClassName: mongodb-disk-lrs
            accessModes: ['ReadWriteOnce']
            resources:
              requests:
                storage: 4Gi
      arbiter:
        enabled: false
        nodeSelector: 
          node: "mongo"
        tolerations:
        - key: "node"
          operator: "Equal"
          value: "mongo"
          effect: "NoExecute"
        size: 1
        affinity:
          antiAffinityTopologyKey: 'failure-domain.beta.kubernetes.io/zone'
        # resources:
        #   limits:
        #     cpu: '300m'
        #     memory: '0.5G'
        #   requests:
        #     cpu: '300m'
        #     memory: '0.5G'
  sharding:
    enabled: false
    configsvrReplSet:
      size: 3
      affinity:
        antiAffinityTopologyKey: 'failure-domain.beta.kubernetes.io/zone'
      podDisruptionBudget:
        maxUnavailable: 1
      expose:
        enabled: false
      # resources:
      #   limits:
      #     cpu: '300m'
      #     memory: '0.5G'
      #   requests:
      #     cpu: '300m'
      #     memory: '0.5G'
      volumeSpec:
        persistentVolumeClaim:
          storageClassName: mongodb-disk-lrs
          accessModes: ['ReadWriteOnce']
          resources:
            requests:
              storage: 4Gi
    mongos:
      size: 1
      nodeSelector: 
        node: "mongo"
      tolerations:
        - key: "node"
          operator: "Equal"
          value: "mongo"
          effect: "NoExecute"
      affinity:
        antiAffinityTopologyKey: 'failure-domain.beta.kubernetes.io/zone'
      podDisruptionBudget:
        maxUnavailable: 1
      # resources:
      #   limits:
      #     cpu: '300m'
      #     memory: '0.5G'
      #   requests:
      #     cpu: '300m'
      #     memory: '0.5G'
      expose:
        exposeType: ClusterIP
  backup:
    enabled: true
    image: '$env:MY_ACR_REGISTRY.azurecr.io/percona-backup-mongodb:2.4.1'
    storages:
      azure-blob:
        type: azure
        azure:
          container: '$env:AKS_MONGODB_BACKUP_STORAGE_CONTAINER_NAME'
          prefix: psmdb
          endpointUrl: 'https://$env:AKS_MONGODB_BACKUP_STORAGE_ACCOUNT_NAME.blob.core.windows.net'
          credentialsSecret: '$env:AKS_AZURE_SECRETS_NAME'
    pitr:
      enabled: false
      oplogOnly: false
      compressionType: gzip
      compressionLevel: 6
    tasks:
      - name: daily-azure-germany
        enabled: true
        schedule: '0 0 * * *'
        keep: 3
        storageName: azure-blob    
        compressionType: gzip
        compressionLevel: 6
"@ | k apply -f - 
```

## Connect to the Percona Server

1. List the Secrets objects by using the kubectl get command:
  
      `k get secrets -n $env:AKS_MONGODB_NAMESPACE`

2. View the Secrets contents to retrieve the admin user credentials by using the kubectl get command:
      `k get secret $env:AKS_MONGODB_SECRETS_NAME -o yaml -n $env:AKS_MONGODB_NAMESPACE`

3. Decode the Base64-encoded login name and password from the output

## Verify the MongoDB cluster

1. To verify your MongoDB cluster, run a container with a MongoDB client and connect its console output to your terminal:

    `k -n "$env:AKS_MONGODB_NAMESPACE" run -i --rm --tty percona-client --image=$env:MY_ACR_REGISTRY.azurecr.io/percona-server-mongodb:6.0 --restart=Never -- bash -il`

2. In a different terminal window, verify that the pod was successfully created by using the kubectl get command:

    `k get pod percona-client -n $env:AKS_MONGODB_NAMESPACE`

3. Connect to the MongoDB cluster by using the admin user credentials from the previous section in the terminal window that you used to create the percona-client pod:

    ```
    # Note: Replace variables `databaseAdmin` , `databaseAdminPassword` and `$env:AKS_MONGODB_CLUSTER_NAME` with actual values printed in step 3.

    mongosh "mongodb://${databaseAdmin}:${databaseAdminPassword}@cluster-aks-mongodb-mongos.mongodb.svc.cluster.local/admin?replicaSet=rs0&ssl=false&directConnection=true"
    ```

4. List the databases in your cluster by using the show dbs command:

    `show dbs`

## Create a MongoDB backup

You can back up your data to Azure by using one of the following methods:

Manual: Manually back up your data at any time.
Scheduled: Configure backups and their schedules in the CRD YAML. The Percona Operator makes the backups automatically according to the specified schedule.
The Percona Operator can perform either of these backup types:

Logical backup: Query Percona Server for MongoDB for the database data, and then write the retrieved data to the remote backup storage.
Physical backup: Copy physical files from the Percona Server for MongoDB dbPath data directory to the remote backup storage.
Logical backups use less storage but are slower than physical backups.

To store backups on Azure Blob Storage by using Percona, you need to create a secret. You completed this step in an earlier command. For detailed instructions, follow the steps in the Percona documentation about Azure Blob Storage.

---

### Configure scheduled backups

You can define the backup schedule in the backup section of the CRD in mongodb-cr.yaml by using the following guidance:

Set the backup.enabled key to true.
Ensure that the backup.storages subsection contains at least one configured storage resource.
Ensure that the backup.tasks subsection enables backup scheduling.

---

### Perform manual backups

You can make a manual, on-demand backup in the backup section of the CRD in mongodb-cr.yaml by using the following guidance:

Set the backup.enabled key to true.
Ensure that the backup.storages subsection contains at least one configured storage resource.
For more information, see Making on-demand backups.

#### Deploy a MongoDB backup

1. Deploy backup

```
@"
apiVersion: psmdb.percona.com/v1
kind: PerconaServerMongoDBBackup
metadata:
  finalizers:
  - delete-backup
  name: az-backup1
  namespace: $env:AKS_MONGODB_NAMESPACE
spec:
  clusterName: $env:AKS_MONGODB_CLUSTER_NAME
  storageName: azure-blob
  type: logical
"@ | k apply -f -
```

2. Finish the MongoDB backup deployment process by using the following script:

```
while [ "$(k get psmdb-backup -n $env:AKS_MONGODB_NAMESPACE -o jsonpath='{.items[0].status.state}')" != "ready" ]; do echo "waiting for the backup to be ready"; sleep 10; done
```

3. When the process finishes, the backup should return the ready status. Verify that the backup deployment was successful by using the kubectl get command:

```
k get psmdb-backup -n $env:AKS_MONGODB_NAMESPACE
```

4. If you have any problems with the backup, you can view logs from the backup-agent container of the appropriate pod by using the following command:

```
k logs pod/cluster-aks-mongodb-rs0-0 -c backup-agent -n $env:AKS_MONGODB_NAMESPACE
```

--- 

