  
ARG ELASTIC_VERSION
ARG ELASTICSEARCH_USERNAME
ARG ELASTICSEARCH_PASSWORD

# https://www.docker.elastic.co/
FROM docker.elastic.co/logstash/logstash:${ELASTIC_VERSION}

RUN rm -f /usr/share/logstash/pipeline/logstash.conf

RUN echo -e "\
input {\n\
   	beats {\n\
		port => 5045\n\
	}\n\
}\n\
\n\
## Add your filters / logstash plugins configuration here
filter {\n\
 	split {\n\
		field => "events"\n\
		target => "event"\n\
		remove_field => "events"\n\
	}\n\
}\n\
\n\
output {\n\
    elasticsearch {\n\
        hosts => "elasticsearch:9200"\n\
        user => "${ELASTICSEARCH_USERNAME}"\n\
        password => "${ELASTICSEARCH_PASSWORD}"\n\
    }\n\
}\
" > /usr/share/logstash/pipeline/logstash.conf


RUN echo -e "\
---\n\
## Default Logstash configuration from Logstash base image.
## https://github.com/elastic/logstash/blob/master/docker/data/logstash/config/logstash-full.yml
#
http.host: "0.0.0.0"\n\
xpack.monitoring.elasticsearch.hosts: [ "http://elasticsearch:9200" ]\n\
\n\
## X-Pack security credentials
#
xpack.monitoring.enabled: true\n\
xpack.monitoring.elasticsearch.username: ${ELASTICSEARCH_USERNAME}\n\
xpack.monitoring.elasticsearch.password: ${ELASTICSEARCH_PASSWORD}\
" > /usr/share/logstash/config/logstash.yml
