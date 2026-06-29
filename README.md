# Streamer

Projeto escolar de streaming de música desenvolvido com ASP.NET Core, Web API, ASP.NET Core MVC, Entity Framework Core e SQLite.

A aplicação permite criar conta, fazer login, contratar um plano, buscar bandas e músicas, favoritar músicas/bandas e manter playlists. O pagamento é uma simulação: o plano `Individual` aprova a transação e o plano `Premium` retorna transação negada.

## Estrutura

- `src/Streamer.Api`: Web API com endpoints HTTP.
- `src/Streamer.Frontend`: frontend ASP.NET Core MVC que consome a API.
- `src/Streamer.Application`: serviços de aplicação e modelos de entrada/saída.
- `src/Streamer.Domain`: entidades, value objects, repositories e regras de domínio.
- `src/Streamer.Infrastructure`: Entity Framework Core, SQLite, migrations e repositories.
- `tests/Streamer.Tests`: testes unitários de domínio.

## Como rodar

Pré-requisito: .NET SDK instalado.

No Windows/PowerShell, execute na raiz do projeto:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\start-streamer.ps1
```

Para subir sem executar os testes:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\start-streamer.ps1 -SkipTests
```

Para parar API e frontend:

```powershell
powershell -ExecutionPolicy Bypass -File .\scripts\stop-streamer.ps1
```

O script restaura dependências, restaura ferramentas locais, executa testes, libera as portas locais e sobe:

- API: `http://localhost:5088`
- Frontend: `http://localhost:5090`

Usuário demo:

```text
E-mail: aluno@demo.com
Senha: 123456
```

Execução manual:

```powershell
dotnet restore
dotnet test Streamer.slnx
dotnet run --project src/Streamer.Api/Streamer.Api.csproj --urls http://localhost:5088
dotnet run --project src/Streamer.Frontend/Streamer.Frontend.csproj --urls http://localhost:5090
```

## Banco de dados

O projeto usa SQLite local.

A string de conexão fica em:

- [`src/Streamer.Api/appsettings.json`](src/Streamer.Api/appsettings.json)

O Entity Framework é configurado em:

- [`src/Streamer.Infrastructure/InjecaoDependencia.cs`](src/Streamer.Infrastructure/InjecaoDependencia.cs#L23)

A API aplica migrations automaticamente ao iniciar:

- [`src/Streamer.Api/Program.cs`](src/Streamer.Api/Program.cs#L25-L29)

## Matriz das rubricas

| Rubrica | Atendimento no projeto | Evidência |
|---|---|---|
| Camada de apresentação | Frontend MVC em projeto separado, consumindo a API por HTTP. | [`StreamerApiClient`](src/Streamer.Frontend/Services/StreamerApiClient.cs#L7), [`_Layout`](src/Streamer.Frontend/Views/Shared/_Layout.cshtml#L1) |
| Camada de serviços | Serviços de aplicação concentram os casos de uso. | [`AssinaturaAplicacaoServico`](src/Streamer.Application/Servicos/AssinaturaAplicacaoServico.cs#L8), [`PlaylistAplicacaoServico`](src/Streamer.Application/Servicos/PlaylistAplicacaoServico.cs#L8) |
| Camada de negócios | Domínio separado com entidades, value objects e regras. | [`Entity`](src/Streamer.Domain/Core/Entity.cs#L3), [`ValueObject`](src/Streamer.Domain/Core/ValueObject.cs#L3), [`Usuario`](src/Streamer.Domain/Usuarios/Entities/Usuario.cs#L6) |
| Camada de acesso a dados | Infrastructure separada com DbContext e repositories. | [`StreamerDbContext`](src/Streamer.Infrastructure/Dados/StreamerDbContext.cs#L11), [`InjecaoDependencia`](src/Streamer.Infrastructure/InjecaoDependencia.cs#L18) |
| Cadastro e login | API possui endpoints de conta e frontend possui telas de entrada/cadastro. | [`ContasController API`](src/Streamer.Api/Controllers/ContasController.cs#L9), [`Entrar.cshtml`](src/Streamer.Frontend/Views/Conta/Entrar.cshtml#L1) |
| Assinatura e transação | Usuário escolhe plano; transação é autorizada/negada por regra mockada. | [`AssinaturasController`](src/Streamer.Api/Controllers/AssinaturasController.cs#L9), [`ServicoDeAutorizacaoPagamento`](src/Streamer.Domain/Assinaturas/Services/ServicoDeAutorizacaoPagamento.cs#L16) |
| Notificação de transação | A transação é adaptada para mensagem de notificação ao usuário. | [`TransacaoPagamentoAdapter`](src/Streamer.Domain/Notificacoes/AntiCorruptionLayer/TransacaoPagamentoAdapter.cs#L7) |
| Busca de bandas e músicas | API possui endpoint de busca e frontend chama o endpoint. | [`CatalogoController`](src/Streamer.Api/Controllers/CatalogoController.cs#L27), [`StreamerApiClient.Buscar`](src/Streamer.Frontend/Services/StreamerApiClient.cs#L24) |
| Favoritar música/banda | API e frontend permitem favoritar e remover favoritos. | [`FavoritosController`](src/Streamer.Api/Controllers/FavoritosController.cs#L8), [`FavoritoAplicacaoServico`](src/Streamer.Application/Servicos/FavoritoAplicacaoServico.cs#L8) |
| Playlists | CRUD de playlist e associação/remoção de músicas. | [`PlaylistsController`](src/Streamer.Api/Controllers/PlaylistsController.cs#L18-L58), [`Playlist`](src/Streamer.Domain/Playlists/Entities/Playlist.cs#L29-L48) |
| Modelo EF Core | DbContext declara DbSets e mapeamentos das entidades. | [`DbSet`](src/Streamer.Infrastructure/Dados/StreamerDbContext.cs#L17-L26), [`Mapeamentos`](src/Streamer.Infrastructure/Dados/StreamerDbContext.cs#L30-L34) |
| Migrations | Migrations existem no projeto de infraestrutura e são aplicadas na inicialização. | [`Migrations`](src/Streamer.Infrastructure/Dados/Migrations), [`AplicarMigrations`](src/Streamer.Api/Program.cs#L25-L29) |
| Repository pattern | Interfaces no domínio e implementações na infraestrutura. | [`IPlaylistRepository`](src/Streamer.Domain/Playlists/Repositories/IPlaylistRepository.cs#L5), [`PlaylistRepository`](src/Streamer.Infrastructure/Repositories/PlaylistRepository.cs#L8) |
| Injeção de dependência | Repositories e serviços registrados no container. | [`AdicionarInfraestruturaStreamer`](src/Streamer.Infrastructure/InjecaoDependencia.cs#L18-L35) |
| Testes unitários | Testes de domínio com xUnit. | [`PlaylistTests`](tests/Streamer.Tests/PlaylistTests.cs#L7), [`PagamentoTests`](tests/Streamer.Tests/PagamentoTests.cs#L9), [`UsuarioTests`](tests/Streamer.Tests/UsuarioTests.cs#L7) |
| Controle de acesso por assinatura | Frontend bloqueia rotas quando usuário não tem assinatura ativa. | [`AssinaturaObrigatoriaFilter`](src/Streamer.Frontend/Filters/AssinaturaObrigatoriaFilter.cs#L7-L45) |
| Frontend consumindo Web API | Frontend usa HttpClient para consumir endpoints da API. | [`StreamerApiClient`](src/Streamer.Frontend/Services/StreamerApiClient.cs#L7-L129) |
| Script de execução | Script sobe API e frontend em uma máquina nova. | [`start-streamer.ps1`](scripts/start-streamer.ps1#L31-L78) |

## Azure

Este projeto não usa Azure. O objetivo foi manter a execução simples para avaliação escolar, usando SQLite local e servidores locais.

Caso fosse usado Azure em um ambiente real, as soluções seriam:

| Rubrica Azure | Solução conceitual |
|---|---|
| Compreensão do Microsoft Azure | O Azure seria usado como plataforma de hospedagem, banco de dados, configuração e monitoramento da aplicação. |
| Armazenamento de dados no Azure | Dados relacionais poderiam ficar em Azure SQL Database. Arquivos estáticos ou uploads poderiam usar Azure Blob Storage, se o sistema tivesse esse requisito. |
| Serviço SQL do Azure | O SQLite local seria substituído por Azure SQL Database. No código, seria necessário trocar o provider do EF Core para SQL Server e configurar a connection string no Azure. |
| Serviço de aplicativos web do Azure | A API `Streamer.Api` e o frontend `Streamer.Frontend` poderiam ser publicados em Azure App Service, cada um com sua URL e variáveis de configuração. |
| Configuração segura | Secrets e connection strings ficariam nas configurações do App Service ou no Azure Key Vault, não em arquivos versionados. |
| Monitoramento | Logs e métricas poderiam ser acompanhados com Azure Monitor e Application Insights. |

## Observações

- Senhas foram mantidas como string simples, sem criptografia, por premissa escolar definida para simplificar o projeto.
- Pagamentos são mockados, sem integração real.
- O banco SQLite local é ignorado pelo `.gitignore`.
