# Signo sign universal via docker

### Docker commands
- Build

    `docker build -t signosign:latest .`

- Run

    `docker run -d -p 8080:8080 signosign:latest` - run as daemon and stop / remove in Docker UI App

    `docker run -it --rm -p 8080:8080 signosign:latest` - Ctrl + C to stop and delete the container
    

Open browser: http://localhost:8080/signoSignUniversal/pool/login.xhtml