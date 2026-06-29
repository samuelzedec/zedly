FROM mcr.microsoft.com/dotnet/sdk:10.0-alpine AS build
WORKDIR /app

COPY Directory.Build.props Directory.Packages.props nuget.config ./
COPY src/Zedly.Api/Zedly.Api.csproj ./src/Zedly.Api/

RUN dotnet restore ./src/Zedly.Api/Zedly.Api.csproj

COPY src/ ./src/
RUN dotnet build ./src/Zedly.Api/Zedly.Api.csproj \
    --no-restore \
    -C Release 

FROM build AS publish
WORKDIR /app

RUN dotnet publish src/Zedly.Api/Zedly.Api.csproj \
    -c Release \
    -o /app/publish \
    --no-restore \
    --no-build 

FROM mcr.microsoft.com/dotnet/aspnet:10.0-alpine AS runtime
WORKDIR /app

RUN addgroup -g 1000 appgroup && \
    adduser -u 1000 -G appgroup -s /bin/sh -D appuser && \
    apk add --no-cache bash

COPY --from=publish /app/publish .
RUN chown -R appuser:appgroup /app
USER appuser

EXPOSE 8080
ENTRYPOINT ["dotnet", "Zedly.Api.dll"]