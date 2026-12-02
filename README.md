# OpenPassVault
![.NET test (xunit)](https://github.com/dani7354/open-pass-vault/actions/workflows/10-dotnet-test.yml/badge.svg)
![Docker Image Build and Push](https://github.com/dani7354/open-pass-vault/actions/workflows/30-build-docker-images.yml/badge.svg)

A web-based password manager written in .NET - a web API and a Blazor WASM application. The current demo release is running [here](https://opv-demo.stuhrs.dk). It's also possible to run an instance locally by following the steps described below.

## Setup dev environment

### Web API Certificates and TLS
Generate development certificates by running:

`$ dotnet dev-certs https -ep Docker/certs -p <export password>`

This certificate is used both on the host machine and inside the Docker container, as the directory is mounted. See `compose.yaml`.

### Web API .env
`OpenPassVault.API/.env` file for the web api. All environment variables are required. Most of them can be copied to the Docker version, which is located in `Docker/api.env`, but make sure MYSQL_SERVER is updated to "db" (default name of database container in `compose.yaml`).
```
MYSQL_SERVER=127.0.0.1
MYSQL_DATABASE=OpenPassVault
MYSQL_USER=
MYSQL_PASSWORD=

CSRF_TOKEN_KEY=<64 bytes hex>
JWT_SIGNING_KEY=<128 bytes hex>
JWT_AUDIENCE=localhost
JWT_ISSUER=OpenPassVault

ASPNETCORE_URLS=https://+:8080
ASPNETCORE_ENVIRONMENT=Development
ASPNETCORE_Kestrel__Certificates__Default__Password=
ASPNETCORE_Kestrel__Certificates__Default__Path=Docker/certs/certificate.pfx

CORS_ALLOWED_ORIGINS=https://<host>:8443
```

### MySQL .env
`Docker/db.env` for MySQL Docker container.
```
MYSQL_ROOT_PASSWORD=
MYSQL_DATABASE=OpenPassVault
MYSQL_USER=
MYSQL_PASSWORD=
TZ=Europe/Paris
```

### Nginx Certificates and TLS
The Nginx server serving the Blazor app (OpenPassVault.Web) needs certificates in order for TLS to function. Use the `dotnet dev-certs` command as described in a former section to generate a cert and run the following commands to convert the PKCS12 cert to PEM:

`$ openssl pkcs12 -in Docker/certs/certificate.pfx -out Docker/certs/certificate.pem -clcerts -nokeys`

`$ openssl pkcs12 -in Docker/certs/certificate.pfx -out Docker/certs/key.pem -nocerts -noenc`

### Start services
Build and run the two services with the following docker compose command:

`$ docker compose -f compose.yaml -f compose.dev.yaml up --build`


## Setup prod environment

### Configuration
Same as above, but with production settings in the .env files. Also there are a few things to consider when running in production:

Remember to update the `OpenPassVault.Web/wwwroot/appsettings.Production.json` file with the correct API base URL.


### Generate a self-signed certificate for production

`$ openssl req -newkey rsa:4096 -x509 -sha256 -days 3650 -noenc -out Docker/certs/certificate.pem -keyout Docker/certs/key.pem`

Generate a PFX file for the web API:

`$ openssl pkcs12 -export -out Docker/certs/certificate.pfx -inkey Docker/certs/key.pem -in Docker/certs/certificate.pem`

Please update the `ASPNETCORE_Kestrel__Certificates__Default__Password` environment variable in the web API .env file with the password used to generate the PFX file.
