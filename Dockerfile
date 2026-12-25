FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build
ARG SERVICE
WORKDIR /src

COPY ${SERVICE}/${SERVICE}.csproj ${SERVICE}/
RUN dotnet restore ${SERVICE}/${SERVICE}.csproj

COPY ${SERVICE}/ ${SERVICE}/
RUN dotnet publish ${SERVICE}/${SERVICE}.csproj -c Release -o /app --no-restore

FROM mcr.microsoft.com/dotnet/aspnet:10.0
ARG SERVICE
WORKDIR /app
COPY --from=build /app .
ENV ASPNETCORE_URLS=http://+:8080 \
    APP_DLL=${SERVICE}.dll
EXPOSE 8080
ENTRYPOINT ["sh", "-c", "exec dotnet \"$APP_DLL\""]
