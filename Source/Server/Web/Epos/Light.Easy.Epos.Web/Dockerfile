FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

ENTRYPOINT ["dotnet", "Light.Easy.Epos.Web.dll"]

# FROM mcr.microsoft.com/dotnet/aspnet:8.0-bullseye-slim AS base

# # In order to allow ipsec (strongswan) via the default azure load balancer
# # We need to create additonal nodepool (virtual machine scaleset "vmss")
# # With the option: "public ip address per instance"
# # In this way the ipsec trafic is not going thru the load balancer -> else its blocked:
# # ref: https://blog.azureinfra.com/2016/07/09/azure-3rd-party-firewalls-and-vpn/

# RUN apt update -y \
#   && apt install xl2tpd libreswan iproute2 libnss3-tools -y \
#   && ipsec initnss \
#   && mkdir -p /run/pluto \
#   && mkdir -p /var/run/xl2tpd

# EXPOSE 500/udp 1701/udp 4500/udp 5012/tcp

# WORKDIR /build2

# ARG BuildPathSuffix
# COPY ${BuildPathSuffix} .

# CMD cd /etc/ipsec.d && openssl pkcs12 -export -out vodafone.user.p12 -inkey private/vodafonekey.pem -in certs/vodafone.user.pem -certfile cacerts/vodafone.ca.pem -passout pass:1234 \
#     && pk12util -i vodafone.user.p12 -d /var/lib/ipsec/nss -W 1234 \
#     && rm vodafone.user.p12 \
#     && certutil -d /var/lib/ipsec/nss -A -t "C,," -n FFMCSPEIPSEC10.ipsec.arcor-ip.de -i cacerts/ffmcspeipsec10.pem \
#     && ipsec pluto --config /etc/ipsec.conf && xl2tpd \ 
#     && cd /build2 && dotnet "Light.Easy.Epos.Web.dll"