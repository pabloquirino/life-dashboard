# Fase 1: compila e publica a API com o SDK completo.
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
# Copiar o .csproj antes do resto faz o Docker reaproveitar o restore
# quando só o código muda.
COPY LifeDashboard.Api.csproj .
RUN dotnet restore
COPY . .
RUN dotnet publish -c Release -o /app --no-restore

# Fase 2: só o runtime, imagem menor e sem ferramentas de build.
FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /app .
# Roda sem privilégios de root; escuta na porta 8080 (padrão da imagem).
USER $APP_UID
ENTRYPOINT ["dotnet", "LifeDashboard.Api.dll"]
