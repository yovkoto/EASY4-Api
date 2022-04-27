FROM mcr.microsoft.com/dotnet/aspnet:3.1 AS base

# In order to allow ipsec (strongswan) via the default azure load balancer
# We need to create additonal nodepool (virtual machine scaleset "vmss")
# With the option: "public ip address per instance"
# In this way the ipsec trafic is not going thru the load balancer -> else its blocked:
# ref: https://blog.azureinfra.com/2016/07/09/azure-3rd-party-firewalls-and-vpn/

# To not ask questions about our timezone during apt install cmd
ENV TZ=Europe/Berlin
RUN ln -snf /usr/share/zoneinfo/$TZ /etc/localtime && echo $TZ > /etc/timezone

# Strongswan
RUN DEV_PACKAGES="git autoconf automake libtool pkg-config make gcc libcurl4-openssl-dev libgmp3-dev perl python flex bison gettext gperf" && \
  apt -y update && \
  apt -y install \
    xl2tpd bind9 libcurl4 libgmp10 libssl1.1 iproute2 \
    $DEV_PACKAGES && \
    mkdir /strongswan-build && \
    git clone https://e4hw54eah4s36uahbamj7jzk5p5y4boxuyahru7gnmwjjoxtzkyq@dev.azure.com/lightds/Easy4/_git/StrongSwanEdited-5.9.5 /strongswan-build && \
    cd /strongswan-build && \
    chmod 700 . -R && \
    ./autogen.sh && \
    ./configure --sysconfdir=/etc && make all && make install && \
# Clean up
    cd / && rm -R /strongswan-build && \  
    apt -y remove $DEV_PACKAGES && \
    apt -y autoremove && \
    apt clean

EXPOSE 500/udp 1701/udp 4500/udp 5012/tcp

# Dot NET
WORKDIR /build2

ARG BuildPathSuffix
COPY ${BuildPathSuffix} .

CMD ipsec start && mkdir -p /var/run/xl2tpd && xl2tpd && dotnet "Light.Easy.Epos.Web.dll"
