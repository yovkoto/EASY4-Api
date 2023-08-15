# Notice: The db on INT AND PROD is inside the k8s cluster in comparison to Prod

# Notice: we use mongo for all sagas that needs to be stored like a saga is created by some event
# Then saga is waiting for other event / callback during this waiting the saga is perssisted inside mongodb
# We also have option to store sagas into redis but it has limitations
# Redis does not allow correlation of events via custom property: CorrelateBy(x=> x.OrderId)
# Redis allows only via: CorrelateById() this why we fallback to mongodb

k config use-context k8s-test # Mongo is part of the kubernetes as a 1 instance app

# Use separate client to connect to mongodb via port forwarding the traffic
k get svc # Check what is the port of mongodb service ussaly its: 27017
k port-forward svc/mongodb 27017:27017

# Use some kind of mongodb client like "MongoDB Compass" to connect to localhost:27017
# but use also username / password if any + authSource=admin (The auth db) + and currentDb: easy4_test

-------------------------------------------------------------
k config use-context k8s-prod # Mongo is part of the kubernetes as a 1 instance app

# Use separate client to connect to mongodb via port forwarding the traffic
k get svc # Check what is the port of mongodb service ussaly its: 27017
k port-forward svc/mongodb 27017:27017

# Use some kind of mongodb client like "MongoDB Compass" to connect to localhost:27017
# but use also username / password if any + authSource=admin (The auth db) + and currentDb: easy4_prod
