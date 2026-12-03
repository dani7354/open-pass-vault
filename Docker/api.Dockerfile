ARG DOTNET_VER=11.0

FROM mcr.microsoft.com/dotnet/aspnet:${DOTNET_VER} AS base
EXPOSE 8443
WORKDIR /app

FROM mcr.microsoft.com/dotnet/sdk:${DOTNET_VER} AS build
WORKDIR /src
COPY OpenPassVault.sln .
COPY OpenPassVault.API/ OpenPassVault.API/
COPY OpenPassVault.Shared/ OpenPassVault.Shared/
WORKDIR /src/OpenPassVault.API/
RUN dotnet restore

WORKDIR /src/OpenPassVault.API
RUN dotnet build OpenPassVault.API.csproj -c Release -o /app/build

FROM build AS publish
RUN dotnet publish OpenPassVault.API.csproj -c Release -o /app/publish --no-restore

FROM base AS final

ARG USER=openpassvault
ARG GROUPNAME=$USER
ARG UID=4444
ARG GID=7777

# Install dependencies for SkiaSharp, see https://stackoverflow.com/questions/74063162/deploy-skiasharp-on-a-container-running-net-6-alpine-linux
RUN apt update && \
    apt install -y libfontconfig1 libice6 libsm6 && \
    apt clean

RUN groupadd --system --gid $GID $GROUPNAME && \
    useradd --system --no-create-home --uid $UID --gid $GID --shell /usr/sbin/nologin $USER
    
WORKDIR /app
COPY --from=publish /app/publish .
RUN chown -R $USER:$GROUPNAME /app

USER $USER
ENTRYPOINT ["dotnet", "OpenPassVault.API.dll"]
