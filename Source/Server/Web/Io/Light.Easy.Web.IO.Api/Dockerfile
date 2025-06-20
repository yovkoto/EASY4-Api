FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

# Install dependencies
# RUN apt update && DEBIAN_FRONTEND=noninteractive apt install strongswan-swanctl strongswan-charon libcharon-extra-plugins iproute2 net-tools iputils-ping iptables procps -y && apt clean && rm -rf /var/lib/apt/lists/*

# Create directories
# RUN mkdir -p /etc/swanctl/conf.d /var/log/swanctl

# Copy your config files
# COPY ./vpn/swanctl.conf /etc/swanctl/swanctl.conf
# COPY ./vpn/strongswan.conf /etc/strongswan.conf
# COPY ./vpn/charon.conf /etc/strongswan.d/charon/charon.conf
# COPY ./vpn/logger.conf /etc/strongswan.d/charon-systemd/logger.conf

# COPY ./vpn/entrypoint.sh /entrypoint.sh
# RUN chmod +x /entrypoint.sh

# Entry point: start charon and initiate connection
# ENTRYPOINT ["/usr/bin/bash"]

# CMD ["/entrypoint.sh"]

# cd D:\AzureDevOps\Easy4\Api\Source\Server\Web\Io\Light.Easy.Web.IO.Api
# docker build --build-arg BuildPathSuffix=./bin/Debug/net8.0 -t easy4-io:local -f Dockerfile .

# cd D:\AzureDevOps\Easy4\Api\Source\Server
# docker compose -f docker-compose.local.yml -p easy4-dev up --build
# docker compose -f docker-compose.local.yml -p easy4-dev up --build easy4-io

ENTRYPOINT ["dotnet", "Light.Easy.Web.IO.Api.dll"]