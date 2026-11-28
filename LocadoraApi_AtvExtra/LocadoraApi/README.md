# LocadoraApi

Projeto da atividade prática de Programação Orientada a Objetos, usando C# e ASP.NET Core Web API (.NET 10).

## Executar

No terminal, dentro da pasta `LocadoraApi`:

```bash
dotnet restore
dotnet run
```

Abra o endereço indicado no terminal e acrescente `/swagger` para testar os endpoints.

## Endpoints

- `GET /api/Veiculos` — lista os veículos.
- `POST /api/Veiculos/carro` — cadastra um carro.
- `GET /api/Veiculos/{id}/valor` — calcula o valor acumulado da locação.

Exemplo de JSON para cadastrar um carro:

```json
{
  "placa": "QWE4R56",
  "modelo": "Argo",
  "anoFabricacao": 2024,
  "numeroPortas": 4
}
```

O repositório começa com o Gol (Id 1) e a CG 160 (Id 2). O próximo veículo cadastrado recebe Id 3.
