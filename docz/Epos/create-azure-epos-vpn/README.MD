# Procedure of VPN creation from our Azure to Epos.

<img src="/docz/Epos/create-azure-epos-vpn/images/Virtual-Network-Gateways.svg" width="18" height="18">

<img src="./docz/Epos/create-azure-epos-vpn/images/Virtual-Network-Gateways.svg" width="18" height="18">

<img src="./images/Virtual-Network-Gateways.svg" width="18" height="18"> 

![](/docz/Epos/create-azure-epos-vpn/images/10079-icon-service-ExpressRoute-Circuits.svg)

![](./docz/Epos/create-azure-epos-vpn/images/10079-icon-service-ExpressRoute-Circuits.svg)

![](./images/10079-icon-service-ExpressRoute-Circuits.svg)
---

## ![](./images/10079-icon-service-ExpressRoute-Circuits.svg) Create ExpressRoute Circuit via Azure Portal (part 1)

1. Search for ExpressRoute circuits -> Create
2. Basics -> pick region / resource group / name
3. In Configuration pick:
   - Port type: `Provider`
   - Create new or import from classic: Create new
   - Provider: `DE-CIX`
   - SKU: `Standard`
   - Billing model: Metered
   - Allow classic operations: No

4. Review and create
5. After creation go to Settings:
    - Peering location: `Frankfurt`
    - Bandwidth: `200 Mbps`

6. Copy and give the service key to **remote party**.
7. Wait for provider status to be `Provisioned` from the **remote party** also Circuit status: `Enabled`

    ![](./images/screenshot_express_circuit.png)


## ![](./images/10075-icon-service-Virtual-Networks-(Classic).svg)  Create Azure Virtual Network (vnet) that later will be used by the Kubernetes cluster (k8s)

1. In newly resource group create Azure virtual network with folowing subnets:
- 10.245.25.0/24 -> node subnet
- 10.244.0.0/16 -> pod subnet
- 10.133.46.0/25 -> epos pod subnet must be 10.133.46.0/24 but we devided on half /24

2. Create also to this vNet an GatewaySubnet: 10.0.0.0/24
3. Create same devision of address spaces: u need to have x4 address spaces as u have x4 subnets
4. During creation of the Cluster or an Node Pool in later steps we use this custom subnets, also cluster must be with unique service CIDRs like this:

    --service-cidr  10.246.11.0/24 (for `az aks create` only)

    --dns-service-ip 10.246.11.10 (for `az aks create `only)

    --pod-subnet-id (for both: `az aks create` or `az aks nodepool add`)

    --vnet-subnet-id (the node subnet, for both: `az aks create` or `az aks nodepool add`)

    ![](./images/screenshot_vnet_subnets.png)

## <img src="/docz/Epos/create-azure-epos-vpn/images/Virtual-Network-Gateways.svg&sanitize=true" width="18" height="18"> Create Azure Virtual Network Gateway 

1. Create -> Basics
   - Gateway type: `ExpressRoute`
   - SKU: `Standard`
   - Virtual network: one created from steps above
   - Subnet: is autosed to `GatewaySubnet`
   - Public IP address: Create new
   - Public ip name: some name
   - Public ip SKU: `Standard`
   - Review + Create (**Min creation time -> 45 minutes**)
        ![](./images/screenshot_vnet_gate.png)

## ![](./images/10079-icon-service-ExpressRoute-Circuits.svg) Create ExpressRoute Circuit via Azure Portal (part 2)

*Go to the ExpressRoute Circuit from part 1*

1. In Peerings -> Azure private (click) (given from **remote party**)

    - Peer ASN: `64588`
    - Subnets: IPv4
    - Primary subnet: `169.254.237.8/30`
    - Secondary subnet: `169.254.237.12/30`
    - VLAN ID: `120`
    - Shared key: `ffDUEgFFFHzzbHVa`
    - Click: Save
    - Check status is provisioned and ips asigned !

## <img src="./images/networking-81-Connections.svg" width="18" height="18"> Connect ExpressRoute Circuit with Virtual Network Gateway (in the same subscription)

1. In ExpressRoute Circuit -> Connections -> Add (Basics):

    - Pick Subscription and Resource Group and Name
    - Connection type: `ExpressRoute`
    - In Settings: pick the vnet gateway and the ExpressRoute circuit
    - Routing weight: `0`

## <img src="./images/networking-81-Connections.svg" width="18" height="18"> Connect ExpressRoute Circuit with Virtual Network Gateway (in other subscription)

1. In ExpressRoute Circuit -> Authorizations:

    - Create new
    - Copy the Authorization key and Name

2. In ExpressRoute Circuit -> Connections -> Add (Basics):

    - Pick Subscription that **belongs to the VNet Gateway**
    - Set Resource Group and Name
    - Connection type: `ExpressRoute`
    - In Settings: pick the vnet gateway and check: `Redeem authorization` checkbox
    - Paste the `Authorization key` and `Peer circuit URI`
    - Routing weight: `0`
    - Review + Create

## Checks

1. Go to ExpressRoute circuit
2. Peerings
3. Select (Only mark) the Azure Private (Witch needs to be status provisioned)
4. Click `View Route table` button

   ![](./images/screenshot_express_circuit_checks.png)

## Checks after cluster creation:

1. Check if specific pods are scheduled on the `special node` that will route trafic thruew epos azure vpn: (look for IP and Node)
    
    > k describe po easy4-epos-0

2. Check for ping :
    > k exec -it easy4-epos-0 -- bash c- "apt update; apt install iputils-ping -y; ping 139.7.254.5"

3. Check settings of pod and logs:

    > k logs -f easy4-epos-0

## Summary
>Basic idea of whole is a kubernetes cluster to have `special node` with specific ip range of `10.133.46.0/24` that will be used for apps that are scheduled on that node (epos pods).
>
>Apps scheduling on specific node can be done via nodeSelector and tolerations (that match node taints).
>
>Also that node / nodepool can reject other pods via `node taints`.
>
>They will automaticly use the vnet + gateway + express route to connect to epos server with address: `139.7.254.5`.
