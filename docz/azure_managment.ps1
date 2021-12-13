# Scaling pods
## Test
kubectl config use-context k8s-test
kubectl config set-context --current --namespace=easy4
kubectl scale statefulset easy4-storage --replicas=1
kubectl scale statefulset easy4-osf --replicas=1
kubectl scale statefulset easy4-otelo --replicas=1
kubectl scale statefulset easy4-epm --replicas=1
kubectl scale statefulset easy4-log --replicas=1
kubectl scale statefulset easy4-cable --replicas=1
kubectl scale statefulset easy4-gateway --replicas=1
kubectl scale statefulset easy4-epos --replicas=1
kubectl scale statefulset easy4-sso --replicas=1
kubectl scale statefulset easy4-store --replicas=1
kubectl scale statefulset easy4-unity --replicas=0
kubectl scale statefulset easy4-dsl --replicas=0
kubectl scale statefulset easy4-vf --replicas=0
kubectl scale statefulset redis-ui --replicas=0

## Prod
kubectl config use-context k8s-prod
kubectl config set-context --current --namespace=easy4
kubectl scale statefulset easy4-storage --replicas=2
kubectl scale statefulset easy4-osf --replicas=2
kubectl scale statefulset easy4-otelo --replicas=2
kubectl scale statefulset easy4-epm --replicas=2
kubectl scale statefulset easy4-log --replicas=2
kubectl scale statefulset easy4-cable --replicas=1
kubectl scale statefulset easy4-gateway --replicas=2
kubectl scale statefulset easy4-epos --replicas=1
kubectl scale statefulset easy4-sso --replicas=1
kubectl scale statefulset easy4-store --replicas=1
kubectl scale statefulset easy4-unity --replicas=0
kubectl scale statefulset easy4-dsl --replicas=0
kubectl scale statefulset easy4-vf --replicas=0
kubectl scale statefulset redis-ui --replicas=0


# Jobs
kubectl get cronjobs      # scheduled jobs
kubectl get jobs          # get past executions
kubectl delete jobs --all # clear history of past executions

## Manual run cron cleanup job
kubectl delete job/cleanup-job-0
kubectl create job --from=cronjob/cleanup cleanup-job-0
kubectl logs -f jobs/cleanup-job-0


# Queues / Topics
az login

# List subscriptions
az account subscription list

# Change subscription to easy4PROD
az account set --subscription "AA_easy4INT"

## Test
az servicebus topic list -g GermanyResourceGroup --namespace-name easy4-test | grep name\":
az servicebus queue list -g GermanyResourceGroup --namespace-name easy4-test | grep name\":


az servicebus topic delete -g GermanyResourceGroup --namespace-name easy4-test --name "light.easy.cable.web.messaging.messages~iexpired"
az servicebus queue delete -g GermanyResourceGroup --namespace-name easy4-test --name "light.easy.epos.web.messaging.savetoftpconsumer"

## Prod
az account set --subscription "AA_easy4PROD" 
az servicebus topic list -g easy4ProdResourceGroup --namespace-name easy4prod | grep name\":
az servicebus queue list -g easy4ProdResourceGroup --namespace-name easy4prod | grep name\":


az servicebus topic delete -g easy4ProdResourceGroup --namespace-name easy4prod --name "light.easy.cable.web.messaging.messages~iexpired"
az servicebus queue delete -g easy4ProdResourceGroup --namespace-name easy4prod --name "light.easy.epos.web.messaging.savetoftpconsumer"
