# Easy4.Api 

[![Build status](https://dev.azure.com/lightds/Easy4/_apis/build/status/Easy4-Test)](https://dev.azure.com/lightds/Easy4/_build/latest?definitionId=9)

[![Quality Gate Status](http://83.169.48.73:9000/api/project_badges/measure?project=Easy4_Api_AYllqwBE_GqxX3cqoSdB&metric=alert_status&token=sqb_13c49211ae2c7362dc8a998b739d11439f55201c)](http://83.169.48.73:9000/dashboard?id=Easy4_Api_AYllqwBE_GqxX3cqoSdB)

---

## Runing on localhost (needs docker for win with linux containers) 
1. Requirements:

commit in dev branch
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


4. Migrations
   
   1. Check connection strings (**and ensure the point to Test**) inside: Data/Migrations/***Light.Easy.Migrations.Executor***/**appsettings.Migrations.json**
   2. Set the project: **Light.Easy.Migrations.Executor** as Startup project.
   3. Open `Nuget Package Managment Console`
   4. Set default project inside console to your desired Migrations assembly: 

       - Light.Easy.Migrations.Booking
       - Light.Easy.Migrations.Epm
       - Light.Easy.Migrations.Log
       - Light.Easy.Migrations.Osf

   5. run in console: `Add-Migration createTblLogSendMessages -Context LogDbContext`
   
   6. run in console: `Update-Database -Context LogDbContext`

        - Context parameter is based on the database (schema) we want to apply our migration to: LogDbContext | EpmDbContext | BookingDbContext | OsfDbContext

   7. Apply the migration manually on prod Manually:
   
        - use DDL sql (create table, alter table alter column)
        - insert a record to: __EFMigrationsHistory with the last record witch was applied to test on step 6.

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

