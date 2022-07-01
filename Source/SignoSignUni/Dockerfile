FROM tomcat:8.0.39-jre8

# RUN sed -i 's/port="8080"/port="4287"/' ${CATALINA_HOME}/conf/server.xml

ADD signoSignUniversal.war ${CATALINA_HOME}/webapps/
ADD tomcat-users.xml ${CATALINA_HOME}/conf/

RUN chmod 777 ${CATALINA_HOME}/logs/ -R

EXPOSE 8080

CMD ["catalina.sh", "run"]