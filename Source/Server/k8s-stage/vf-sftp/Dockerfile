FROM alpine:3.19.1

RUN apk add --no-cache openssh bash shadow && \
    adduser -s /bin/bash -D vodafone && \
    passwd -d vodafone && \
    ssh-keygen -A

EXPOSE 22

CMD /usr/sbin/sshd -D -e -f /etc/ssh/sshd_config