# Mongo DB deployment

`k create ns db`

`k config set-context --current --namespace=db`

`k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\mongo\mongodb-deployment.yaml`

## If u want to provide external access to mongo it should be read-only to view only the resources in namespace: db

 1. It can be done by creating: Role, RoleBinding and a ServiceAccount, ServiceAccountToken in namespace: db:

    `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\mongo\rbac-readonly-mongo.yaml`

 2. Get the name of the token created with the Service Account:

    `k get secret mongo-readonly-sa-token -n db -o jsonpath='{.data.token}'`

    ** Decode it using base64 decoder! **

 3. Connect via kubectl with the new token:


    `k config set-credentials mongo-readonly-user --token=<REPLACE_WITH_TOKEN>`

 4. Check the user is added:

    `k config view`

 5. Set a new context using the user and existing cluster definition:

    `k config set-context mongo-readonly-context-int --cluster=k8s-int --namespace=db --user=mongo-readonly-user`

 6. Use the new context

    `k config use-context mongo-readonly-context-int`

