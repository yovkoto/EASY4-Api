# Easy4.Api 

[![Build status](https://dev.azure.com/lightds/Easy4/_apis/build/status/Easy4-Test)](https://dev.azure.com/lightds/Easy4/_build/latest?definitionId=9)

---

## Runing on localhost (needs docker for win with linux containers) 
1. Requirements:


    Run in separate terminals:

   - ```docker run -it --rm --name=redis -p 6379:6379 --hostname=redis redis:latest```

   - ```docker run -it --rm --name=rabbit -p 15672:15672 -p 5672:5672 --hostname=rabbit masstransit/rabbitmq:latest```

2. Config your startup web project/s and start them.

---

## Build / Deploy Docker Images for minikube or kubernetes (k8s) 

1. Prepare Env Variables + generate config files

    Set your env variables in .env file.

    Configure to replace the env variables referenced in docker-compose and generate new file with all replaced variables.

    ```docker-compose -f docker-compose.yml -p easy4-dev config > docker-compose-minukube.yml```

    Generate k8s config file used for deployment to minikube or k8s.

    ```kompose convert -f docker-compose-minukube.yml -o minikube.yaml```

2. Build Docker Images

    ```dotnet build -c Release Light.Easy.sln```

    ```docker-compose -f docker-compose-minukube.yml -p easy4-dev build```

3. Deploy to kubernetes (creates / updates services)

   1. Select kubernetes context:

        ```kubectl config get-contexts``` List all k8s context`s

        ```kubectl config use-context minikube``` Set default context to use with kubectl commands

   2. Namespace creation and default selected namespace:

        ```kubectl get namespace``` List all namespaces in current context.

        ```kubectl create namespace easy4``` Do this once => creates new kubernetes namespace with name easy4

        ```kubectl config set-context --current --namespace=easy4``` Sets default namespace to easy4
    
   3. Apply services to k8s
    
        ```kubectl apply -f minikube.yaml -n easy4```

---

## Start build on Test / Deploy to Azure K8s

```git checkout Test && git rebase Dev && git push && git checkout Dev```

---

## Kubectl commands

List all k8s context`s

```kubectl config get-contexts``` 

Set default context to use with kubectl commands

```kubectl config use-context minikube``` Set default context to use with kubectl commands

Set default namespace for current context:

```kubectl config set-context --current --namespace=easy4```

View running services:

```kubectl get svc -n easy4```

```kubectl describe svc easy4-osf-load -n easy4```

```kubectl get svc easy4-osf-load -n easy4```

View running pods:

```kubectl get pods -n easy4```

View logs for pod:

```kubectl logs --follow easy4-osf-66f6c8986c-kx6jh```

View all in namespace (-n)

```kubectl get pods,services,deployments,jobs -n easy4```

SSH to a pod

```kubectl exec --stdin --tty easy4-osf-load -- /bin/bash```

```kubectl exec --stdin --tty easy4-osf-load-55b5fcd4fd-zrbjg -- /bin/sh```

