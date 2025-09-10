# UserSessionApp (MongoDB + Redis) – .NET 8 Web API

Implementa o caso de uso:
- Verificar cache (Redis) para dados de sessão do usuário.
- Se não existir, buscar no MongoDB, salvar no Redis por 15 minutos e retornar com baixa latência.

## Como rodar

1) Suba MongoDB e Redis via Docker (ou use instalações locais):

```bash
docker run -d --name mongo -p 27017:27017 mongo:6
docker run -d --name redis -p 6379:6379 redis:7
```

2) Restaure e rode a API:

```bash
cd UserSessionApp/UserSessionApp.Api
dotnet restore
dotnet run
```

3) Teste o endpoint:

```bash
curl -X POST http://localhost:5000/api/auth/login   -H "Content-Type: application/json"   -d '{ "email": "alguem@teste.com" }'
```

> OBS: Certifique-se de possuir um documento no MongoDB em `UserSessionDb.Users` com o campo `Email` correspondente.

## Estrutura

- `Models/User.cs` – classe do usuário (Id, Name, Email, LastAccess)
- `Repositories/UserRepository.cs` – acesso ao MongoDB (IMongoCollection)
- `Services/CacheService.cs` – cache Redis (StackExchange.Redis)
- `Services/UserService.cs` – orquestra cache + banco
- `Controllers/AuthController.cs` – endpoint `POST /api/auth/login`

## Configurações

Edite `appsettings.json` se necessário:

```json
{
  "ConnectionStrings": {
    "Mongo": "mongodb://localhost:27017",
    "Redis": "localhost:6379"
  }
}
```
