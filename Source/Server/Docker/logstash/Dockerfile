  
ARG ELASTIC_VERSION

# https://www.docker.elastic.co/
FROM docker.elastic.co/logstash/logstash:${ELASTIC_VERSION}

RUN rm -f /usr/share/logstash/pipeline/logstash.conf
COPY ./pipeline /usr/share/logstash/pipeline/
COPY ./config /usr/share/logstash/config/