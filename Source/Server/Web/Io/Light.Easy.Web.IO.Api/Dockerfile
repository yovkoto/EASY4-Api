FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base

WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

# Install dependencies
RUN apt update && DEBIAN_FRONTEND=noninteractive apt install strongswan-swanctl strongswan-charon libcharon-extra-plugins iproute2 net-tools iputils-ping iptables procps -y && apt clean && rm -rf /var/lib/apt/lists/*

# Create directories
RUN mkdir -p /etc/swanctl/conf.d /var/log/swanctl

# Copy your config files
COPY ./vpn/swanctl.conf /etc/swanctl/swanctl.conf
COPY ./vpn/strongswan.conf /etc/strongswan.conf
COPY ./vpn/charon.conf /etc/strongswan.d/charon/charon.conf
COPY ./vpn/logger.conf /etc/strongswan.d/charon-systemd/logger.conf

COPY ./vpn/entrypoint.sh /entrypoint.sh
RUN chmod +x /entrypoint.sh

# Entry point: start charon and initiate connection
ENTRYPOINT ["/usr/bin/bash"]

CMD ["/entrypoint.sh"]

# cd D:\AzureDevOps\Easy4\Api\Source\Server\Web\Io\Light.Easy.Web.IO.Api
# docker build --build-arg BuildPathSuffix=./bin/Debug/net8.0 -t ioms:latest -f Dockerfile.vpn .

# docker run --rm -it --name ioms --network easy4-dev_backend -p 5017:5017 --cap-add=NET_ADMIN --device /dev/net/tun -e ASPNETCORE_ENVIRONMENT=Development -e ASPNETCORE_URLS=http://0.0.0.0:5017 -v "$env:USERPROFILE/appsettings.Docker.Shared.json:/root/appsettings.Shared.json" -v "${PWD}/bin/Debug/net8.0:/build2" -v "$appdata/Microsoft/UserSecrets/io/secrets.json:/root/.microsoft/usersecrets/io/secrets.json" ioms:latest

# docker run --rm --name ioms --network easy4-dev_backend --privileged -p 5017:5017 -p 500:500/udp -p 4500:4500/udp --cap-add=NET_ADMIN -e ASPNETCORE_ENVIRONMENT=Development -e ASPNETCORE_URLS=http://0.0.0.0:5017 -v "$env:USERPROFILE/appsettings.Docker.Shared.json:/root/appsettings.Shared.json" -v "${PWD}/bin/Debug/net8.0:/build2" -v "$appdata/Microsoft/UserSecrets/io/secrets.json:/root/.microsoft/usersecrets/io/secrets.json" ioms:latest