FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
WORKDIR /src
COPY TitanFitnessApi.Entities/TitanFitnessApi.Entities.csproj TitanFitnessApi.Entities/
COPY TitanFitnessApi.Repos/TitanFitnessApi.Repos.csproj TitanFitnessApi.Repos/
COPY TitanFitnessApi.Services/TitanFitnessApi.Services.csproj TitanFitnessApi.Services/
COPY TitanFitnessApi/TitanFitnessApi.csproj TitanFitnessApi/
RUN dotnet restore TitanFitnessApi/TitanFitnessApi.csproj
COPY . .
RUN dotnet publish TitanFitnessApi/TitanFitnessApi.csproj -c Release --no-restore -p:UseAppHost=false -o /out

FROM mcr.microsoft.com/dotnet/aspnet:10.0
WORKDIR /app
COPY --from=build /out/ ./
ENV ASPNETCORE_ENVIRONMENT=Production
USER $APP_UID
EXPOSE 10000
ENTRYPOINT ["sh", "-c", "exec dotnet TitanFitnessApi.dll --urls http://0.0.0.0:${PORT:-10000}"]
