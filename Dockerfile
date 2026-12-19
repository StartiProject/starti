# syntax=docker/dockerfile:1
# Contexto do build: raiz do repositório (a imagem leva content/, ADR 0010). O que entra está em Dockerfile.dockerignore.
# Dentro da imagem, os arquivos ficam nos mesmos caminhos do repositório: o .editorconfig e o ../../../content
# do .csproj da API funcionam igual ao build local.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo

# Restaura primeiro, só com os .csproj, para aproveitar o cache de camadas.
COPY .editorconfig ./
COPY api/Directory.Build.props api/StartTI.slnx api/
COPY api/src/StartTI.Domain/StartTI.Domain.csproj api/src/StartTI.Domain/
COPY api/src/StartTI.Application/StartTI.Application.csproj api/src/StartTI.Application/
COPY api/src/StartTI.Infrastructure/StartTI.Infrastructure.csproj api/src/StartTI.Infrastructure/
COPY api/src/StartTI.Persistence/StartTI.Persistence.csproj api/src/StartTI.Persistence/
COPY api/src/StartTI.Api/StartTI.Api.csproj api/src/StartTI.Api/
RUN dotnet restore api/src/StartTI.Api/StartTI.Api.csproj

COPY api/src/ api/src/
COPY content/ content/
RUN dotnet publish api/src/StartTI.Api/StartTI.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "StartTI.Api.dll"]
