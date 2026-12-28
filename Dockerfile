# syntax=docker/dockerfile:1

FROM mcr.microsoft.com/dotnet/sdk:10.0.405-noble AS publish
WORKDIR /source
ENV CI=true
COPY nuget.config global.json Directory.Build.props ./
COPY --parents src/**/*.csproj src/**/packages.lock.json ./
RUN dotnet restore src/Firstlight.Api
COPY src src
RUN dotnet publish src/Firstlight.Api --no-restore -c Release -r linux-x64 --no-self-contained -p:UseAppHost=false -o /app

FROM mcr.microsoft.com/dotnet/aspnet:10.0.16-noble-chiseled
WORKDIR /app
COPY --from=publish /app .
COPY samples /samples
USER $APP_UID
EXPOSE 8080
ENTRYPOINT ["dotnet", "Firstlight.Api.dll"]
