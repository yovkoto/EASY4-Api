#!/bin/bash
set -e

# Enable IPv4 forwarding (required for VPN routing/NAT)
sysctl -w net.ipv4.ip_forward=1

ifconfig

# Start the VPN daemon (run in background)
charon-systemd &

# Wait a bit for charon to be ready
sleep 3

# Load all configs
swanctl --load-all

# Initiate VPN
# swanctl --initiate --child kyci_docker
#
#sleep 3

# Hide-NAT for Vodafone SMSC -> already via snat-updown.sh called from swanctl.conf
# iptables -t nat -A POSTROUTING -s 10.210.8.64/32 -d 10.0.0.0/16 -j SNAT --to-source 10.210.8.64

# Route SMSC subnet through the tunnel interface (charon usually names it ipsec0)  -> already via snat-updown.sh called from swanctl.conf
# ip route add 10.0.0.0/16 dev ipsec0 src 10.210.8.64

dotnet Light.Easy.Web.IO.Api.dll
