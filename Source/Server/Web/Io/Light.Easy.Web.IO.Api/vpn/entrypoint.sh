#!/bin/bash
set -e

/usr/lib/ipsec/charon &   # Explicit path to charon
sleep 2

swanctl --load-all

sleep 2

# # 1) bring up the VPN
swanctl --initiate --child kyci_docker

# # 2) shove 172.27.0.0/16 into the main table **before** ipsec’s table 220
ip rule add pref 219 to 172.27.0.0/16 lookup main

# # (verify)
# ip rule show   # look for "219: ... to 172.27.0.0/16 lookup main"
# ip route show table main   # should list 172.27.0.0/16 → eth0
# ip route show table 220    # default via ipsec0

ifconfig

# Wait forever to keep container running
# dotnet "Light.Easy.Web.IO.Api.dll"


while true; do sleep 30; done;