# Mongo DB deployment

`k create ns db`

`k config set-context --current --namespace=db`

`k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\mongo\mongodb-deployment.yaml`

## If u want to provide external access to mongo it should be read-only to view only the resources in namespace: db

 1. It can be done by creating: Role, RoleBinding and a ServiceAccount, ServiceAccountToken in namespace: db:

      `k apply -f D:\AzureDevOps\Easy4\Api\Source\Server\k8s-test\mongo\rbac-readonly-mongo.yaml`

      role.rbac.authorization.k8s.io/mongo-read-only-role created

      rolebinding.rbac.authorization.k8s.io/mongo-read-only-role-binding created

      serviceaccount/mongo-readonly-sa created
      
      secret/mongo-readonly-sa-token created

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

## Collections / Documents Count / Mask need and Fields that needs to be Masked.

```

db.getCollectionNames().sort().forEach(collection =>
{  
	const docsCount = db.runCommand({count: collection});
	print(`${collection} ${docsCount.n}`)
});
 
AccountProperties 187 -> No mask
CmSupportEntity 243 -> No mask
CustomerLoginEntity 30 -> No mask
CustomerPassword 0 -> No mask
CustomerPasswordMG 24593 -> Needs mask on fields: data (Object)
EposFile 949457 -> Needs mask on fields: Content(String), Responses(Object [])
MongoLogEntity 0 -> No mask
NbaResult 136413 -> No mask
RankedResult 17626 -> Needs mask on fields: Msisdn (String)
User 4579509 -> Needs mask on fields: EntityData
light.easy.ds.api.messaging.sagas.signstate 3026 -> No mask
light.easy.gateway.api.messaging.sagas.getsupporttypesstate 18 -> Needs mask on fields: GetTypesResponse (Object)
light.easy.gateway.api.messaging.sagas.validateaddressesstate 3 -> No mask

db.CustomerPasswordMGV.drop();
db.createView(
  "CustomerPasswordMGV",
  "CustomerPasswordMG",
  [
    {
      $addFields: {
        data: "*****"
      }
    }
  ]
);

db.EposFileV.drop();
db.createView(
  "EposFileV",
  "EposFile",
  [
    {
      $addFields: {
        Content: "*****",
		Responses: "*****"
      }
    }
  ]
);	
		
db.RankedResultV.drop();
db.createView(
  "RankedResultV",
  "RankedResult",
  [
    {
      $addFields: {
        Msisdn: "*** ** ******"
      }
    }
  ]
);

db.UserV.drop();
db.createView(
  "UserV",
  "User",
  [
    {
      $addFields: {
        EntityData: "***"
      }
    }
  ]
);

db.light.easy.gateway.api.messaging.sagas.getsupporttypesstateV.drop()
db.createView(
  "light.easy.gateway.api.messaging.sagas.getsupporttypesstateV",
  "light.easy.gateway.api.messaging.sagas.getsupporttypesstate",
  [
    {
      $addFields: {
        GetTypesResponse: "***"
      }
    }
  ]
);
---------------------------------

db.createRole({
  role: "readOnlyMasked",
  privileges: [
    {
      resource: { db: "easy4_prod", collection: "AccountProperties" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "CmSupportEntity" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "CustomerLoginEntity" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "CustomerPassword" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "CustomerPasswordMGV" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "EposFileV" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "MongoLogEntity" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "NbaResult" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "RankedResultV" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "UserV" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "light.easy.ds.api.messaging.sagas.signstate" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "light.easy.gateway.api.messaging.sagas.getsupporttypesstateV" },
      actions: [ "find" ]
    },
	{
      resource: { db: "easy4_prod", collection: "light.easy.gateway.api.messaging.sagas.validateaddressesstate" },
      actions: [ "find" ]
    }
  ],
  roles: []
});

db.createUser({
  user: "readOnlyUser",
  pwd: "!!As2345prod",
  roles: [{role: "readOnlyMasked", db: "easy4_prod"}]
});

```

