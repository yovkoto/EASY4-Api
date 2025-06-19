#!/bin/bash

case "$PLUTO_VERB" in
    up-client)
        iptables -t nat -A POSTROUTING -s 192.168.0.105 -o $PLUTO_INTERFACE -j SNAT --to-source 10.21.8.64
        ;;
    down-client)
        iptables -t nat -D POSTROUTING -s 192.168.0.105 -o $PLUTO_INTERFACE -j SNAT --to-source 10.21.8.64
        ;;
esac
