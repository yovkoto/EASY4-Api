# Notice: The postgress db is for Temo application not e4 application
# Notice: The db on INT is inside the k8s cluster in comparison to Prod 
# where on Prod is Azure Dedicated Postgress service

k config use-context k8s-test # Postgress is part of the kubernetes as a 1 instance app

# Use separate client to connect to postgress via port forwarding the traffic
k get svc # Check what is the port of temo-postgress service ussaly its: 5432
k port-forward svc/temo-postgress 5432:5432

# Connect to localhost:5432 => u will be connected with postgress on INT
# but use also password if any

-------------------------------------------------------------
k config use-context k8s-prod # Postgress is separate Azure Service 

# Go to Azure Portal -> Azure Database for PostgreSQL servers 
# => Select it => Scroll down to "Networking"
# => add your IP with a descriptive name like "Kyci_Home" / "Office_DE" etc
# => Save changes

# Connect via some postgress client to the connection strings 
# => U can view them in Azure Portal also
# => Use "Connect" tab on the left of Azure Portal for more infos
