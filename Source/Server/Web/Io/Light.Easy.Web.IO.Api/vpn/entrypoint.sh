#!/bin/bash
set -e

rm /var/run/charon.pid || true

/usr/lib/ipsec/charon &   # Explicit path to charon

sleep 3

swanctl --load-all

# # 1) bring up the VPN
# swanctl --initiate --child kyci_docker || true

# # 2) shove 172.27.0.0/16 into the main table **before** ipsec’s table 220
ip rule add pref 219 to 10.21.8.0/24 lookup main || true

# # (verify)
# ip rule show   # look for "219: ... to 172.27.0.0/16 lookup main"
# ip route show table main   # should list 172.27.0.0/16 → eth0
# ip route show table 220    # default via ipsec0

ifconfig || true

# Wait forever to keep container running
dotnet "Light.Easy.Web.IO.Api.dll"


# while true; do sleep 30; done;