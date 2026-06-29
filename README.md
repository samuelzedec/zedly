# Zedly API

API de encurtamento de URLs construída com ASP.NET Core (.NET 10), PostgreSQL e Redis.

## Pré-requisitos

- [.NET 10 SDK](https://dotnet.microsoft.com/download/dotnet/10.0) (`10.0.100` ou superior)
- [Docker](https://www.docker.com/) e Docker Compose
- Conta no [MaxMind](https://www.maxmind.com/) para obter as credenciais do GeoIP2

## Rodando localmente

### 1. Subir a infraestrutura

```bash
docker compose up -d
```

Isso sobe o PostgreSQL (porta `5432`) e o Redis (porta `6379`).

Para subir também o Aspire Dashboard (observabilidade):

```bash
docker compose --profile observability up -d
```

O dashboard fica disponível em `http://localhost:18888`.

### 2. Configurar secrets

As credenciais sensíveis são gerenciadas via [User Secrets](https://learn.microsoft.com/aspnet/core/security/app-secrets). Execute os comandos abaixo a partir da pasta `src/Zedly.Api`:

```bash
dotnet user-secrets set "HashIds:Salt" "<seu-salt>"
dotnet user-secrets set "GeoIp:AccountId" "<seu-account-id>"
dotnet user-secrets set "GeoIp:LicenseKey" "<sua-license-key>"
dotnet user-secrets set "GeoIp:DatabasePath" "<caminho-para-o-arquivo-GeoLite2-City.mmdb>"
```

> O arquivo `.mmdb` pode ser baixado pelo próprio MaxMind ou gerado automaticamente pela API na primeira execução se as credenciais estiverem corretas.

### 3. Aplicar migrations

```bash
dotnet ef database update --project src/Zedly.Api
```

### 4. Rodar a API

```bash
dotnet run --project src/Zedly.Api
```

A API ficará disponível em `https://localhost:7010`.

A documentação interativa (Scalar) estará em `https://localhost:7010/scalar`.

O endpoint de health check estará em `https://localhost:7010/health`.

## Rodando via Docker (todos os serviços)

```bash
docker compose --profile api up -d
```

A API ficará disponível em `http://localhost:8080`.

## Configuração (`appsettings.json`)

| Seção | Chave | Descrição |
|---|---|---|
| `HashIds` | `Salt` | Salt usado para gerar os shortcodes |
| `HashIds` | `MinHashLength` | Tamanho mínimo do shortcode (padrão: `6`) |
| `GeoIp` | `AccountId` | ID da conta MaxMind |
| `GeoIp` | `LicenseKey` | Chave de licença MaxMind |
| `GeoIp` | `DatabasePath` | Caminho absoluto para o arquivo `.mmdb` |
| `GeoIp` | `UpdateIntervalDays` | Intervalo de atualização do banco GeoIP (padrão: `30`) |
| `ConnectionStrings` | `DefaultConnection` | String de conexão com o PostgreSQL |
| `ConnectionStrings` | `RedisConnection` | String de conexão com o Redis |
| `OpenTelemetry` | `Endpoint` | Endpoint OTLP para exportar telemetria (padrão: `http://localhost:18890`) |