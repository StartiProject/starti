# syntax=docker/dockerfile:1
# Contexto do build: raiz do repositório (a imagem leva content/, ADR 0010). O que entra está em Dockerfile.dockerignore.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /repo

# Restaura primeiro, só com os .csproj, para aproveitar o cache de camadas.
COPY .editorconfig Directory.Build.props StartTI.slnx ./
COPY src/StartTI.Domain/StartTI.Domain.csproj src/StartTI.Domain/
COPY src/StartTI.Application/StartTI.Application.csproj src/StartTI.Application/
COPY src/StartTI.Infrastructure/StartTI.Infrastructure.csproj src/StartTI.Infrastructure/
COPY src/StartTI.Persistence/StartTI.Persistence.csproj src/StartTI.Persistence/
COPY src/StartTI.Api/StartTI.Api.csproj src/StartTI.Api/
RUN dotnet restore src/StartTI.Api/StartTI.Api.csproj

COPY src/ src/
COPY content/ content/
RUN dotnet publish src/StartTI.Api/StartTI.Api.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS runtime
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_HTTP_PORTS=8080
EXPOSE 8080
USER $APP_UID
ENTRYPOINT ["dotnet", "StartTI.Api.dll"]
