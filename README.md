# GeradorProvas — Projeto Final POO II

API de cadastro de questões e geração de provas, conforme **Projeto final v4.0** do professor.

## Requisitos

- .NET SDK 10; C# 14; ASP.NET Core MVC Controllers.
- Quatro projetos: Dominio, Aplicacao, Infraestrutura, Apresentacao.
- Sem banco de dados: os repositórios Singleton guardam dados em memória, perdidos ao encerrar o programa.

## Executar no Windows

Abra um terminal na pasta que contém `GeradorProvas.sln`:

```powershell
dotnet --version
dotnet restore
dotnet build
dotnet run --project .\GeradorProvas.Apresentacao --launch-profile GeradorProvas.Apresentacao
```

O endereço local configurado é **http://localhost:5080**. Enquanto o terminal estiver em execução, utilize o arquivo **GeradorProvas.http** no VS Code com a extensão REST Client. Execute as requisições em ordem, porque os IDs dependem dos cadastros anteriores.

## Endpoints

| Método | Rota | Sucesso |
|---|---|---|
| POST | /questoes | 201 |
| GET | /questoes/{id} | 200 (404 se ausente) |
| GET | /questoes?disciplina=...&conteudo=... | 200 |
| POST | /provas | 201 (422 se insuficiente) |
| GET | /provas/{id} | 200 (404 se ausente) |

As questões inválidas e as requisições inválidas de prova devem resultar em HTTP 400. As provas preservam a ordem sorteada quando consultadas novamente.

## Fluxo do POST /provas

`ProvasController.Gerar` → `ServicoGeradorProva.GerarProva` → `IRepositorioQuestoes.Filtrar` → `IEmbaralhador.Embaralhar` → `Prova` → `IRepositorioProvas.Adicionar` → `MapeadorProva.ParaDto` → resposta **201 Created**.

## Observação sobre testes

O ambiente de criação do ZIP não dispõe do executável `dotnet`; por isso, a compilação e os testes de execução devem ser realizados no Windows com o SDK 10. Não confunda validação estática com testes executados.
