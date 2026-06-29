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

As migrations foram organizadas para um banco novo:

- `Inicial`: cria as tabelas, índices e estrutura do banco.
- `SeedsIniciais`: insere os dados necessários para uso da aplicação, incluindo usuário demo, bandas, álbuns, músicas e planos de assinatura.

Os seeds não ficam no `DbContext`; eles ficam em migration própria para que os dados sejam criados junto com o banco.

## Matriz das rubricas

| Grupo da matriz | Critério avaliado | Atendimento no projeto | Evidência |
|---|---|---|---|
| 1. Desenvolvimento de sistemas web e a utilização de arquiteturas em camadas | O aluno desenvolveu a camada de apresentação da aplicação? | Sim. O frontend MVC fica em projeto separado e consome a API por HTTP. | [`Streamer.Frontend`](src/Streamer.Frontend/Streamer.Frontend.csproj), [`StreamerApiClient`](src/Streamer.Frontend/Services/StreamerApiClient.cs#L7), [`_Layout`](src/Streamer.Frontend/Views/Shared/_Layout.cshtml#L1) |
| 1. Desenvolvimento de sistemas web e a utilização de arquiteturas em camadas | O aluno desenvolveu a camada de serviços da aplicação? | Sim. Os casos de uso ficam nos serviços da camada Application. | [`AssinaturaAplicacaoServico`](src/Streamer.Application/Servicos/AssinaturaAplicacaoServico.cs#L8), [`PlaylistAplicacaoServico`](src/Streamer.Application/Servicos/PlaylistAplicacaoServico.cs#L8), [`CatalogoAplicacaoServico`](src/Streamer.Application/Servicos/CatalogoAplicacaoServico.cs#L8) |
| 1. Desenvolvimento de sistemas web e a utilização de arquiteturas em camadas | O aluno desenvolveu a camada de negócios da aplicação? | Sim. O domínio contém entidades, value objects, repositories e serviços de domínio. | [`Entity`](src/Streamer.Domain/Core/Entity.cs#L3), [`ValueObject`](src/Streamer.Domain/Core/ValueObject.cs#L3), [`Usuario`](src/Streamer.Domain/Usuarios/Entities/Usuario.cs#L6), [`ServicoDeAutorizacaoPagamento`](src/Streamer.Domain/Assinaturas/Services/ServicoDeAutorizacaoPagamento.cs#L7) |
| 1. Desenvolvimento de sistemas web e a utilização de arquiteturas em camadas | O aluno desenvolveu a camada de acesso a dados da aplicação? | Sim. A camada Infrastructure concentra EF Core, DbContext, migrations e repositories. | [`StreamerDbContext`](src/Streamer.Infrastructure/Dados/StreamerDbContext.cs#L11), [`PlaylistRepository`](src/Streamer.Infrastructure/Repositories/PlaylistRepository.cs#L8), [`InjecaoDependencia`](src/Streamer.Infrastructure/InjecaoDependencia.cs#L18) |
| 2. Projetar aplicativos Web com ASP.NET MVC e Web API | O aluno desenvolveu o módulo de cadastro e login? | Sim. A API possui endpoints de conta e o frontend possui telas de login/cadastro. | [`ContasController API`](src/Streamer.Api/Controllers/ContasController.cs#L9), [`ContaController MVC`](src/Streamer.Frontend/Controllers/ContaController.cs#L6), [`Entrar.cshtml`](src/Streamer.Frontend/Views/Conta/Entrar.cshtml#L1) |
| 2. Projetar aplicativos Web com ASP.NET MVC e Web API | O aluno desenvolveu o módulo de transação? | Sim. A assinatura chama uma autorização de pagamento mockada e registra a transação. | [`AssinaturasController`](src/Streamer.Api/Controllers/AssinaturasController.cs#L9), [`AssinaturaAplicacaoServico.Assinar`](src/Streamer.Application/Servicos/AssinaturaAplicacaoServico.cs#L61), [`ServicoDeAutorizacaoPagamento`](src/Streamer.Domain/Assinaturas/Services/ServicoDeAutorizacaoPagamento.cs#L16) |
| 2. Projetar aplicativos Web com ASP.NET MVC e Web API | O aluno desenvolveu o módulo de busca de música? | Sim. A API expõe busca de bandas/músicas e o frontend chama esse endpoint. | [`CatalogoController.Buscar`](src/Streamer.Api/Controllers/CatalogoController.cs#L27), [`CatalogoAplicacaoServico.Buscar`](src/Streamer.Application/Servicos/CatalogoAplicacaoServico.cs#L24), [`StreamerApiClient.Buscar`](src/Streamer.Frontend/Services/StreamerApiClient.cs#L24) |
| 2. Projetar aplicativos Web com ASP.NET MVC e Web API | O aluno desenvolveu o módulo de favoritar musica? | Sim. O usuário pode favoritar e remover músicas e bandas favoritas. | [`FavoritosController`](src/Streamer.Api/Controllers/FavoritosController.cs#L8), [`FavoritoAplicacaoServico`](src/Streamer.Application/Servicos/FavoritoAplicacaoServico.cs#L8), [`Catalogo/Index.cshtml`](src/Streamer.Frontend/Views/Catalogo/Index.cshtml#L49) |
| 3. Implementar o acesso a dados utilizando o Entity Framework | O aluno criou o modelo de acesso utilizando EF? | Sim. O `DbContext` declara `DbSet`s e mapeamentos das entidades. | [`DbSet`](src/Streamer.Infrastructure/Dados/StreamerDbContext.cs#L17-L26), [`MapearUsuarios`](src/Streamer.Infrastructure/Dados/StreamerDbContext.cs#L38), [`MapearAssinaturas`](src/Streamer.Infrastructure/Dados/StreamerDbContext.cs#L77) |
| 3. Implementar o acesso a dados utilizando o Entity Framework | O aluno utilizou migrações para criar o banco de dados? | Sim. A migration `Inicial` cria o schema e a migration `SeedsIniciais` popula os dados necessários para uso da aplicação. As migrations são aplicadas na inicialização da API. | [`Inicial`](src/Streamer.Infrastructure/Dados/Migrations/20260629152037_Inicial.cs#L11), [`SeedsIniciais`](src/Streamer.Infrastructure/Dados/Migrations/20260629152047_SeedsIniciais.cs#L11), [`InicializadorBanco`](src/Streamer.Infrastructure/Dados/InicializadorBanco.cs#L5), [`Program.cs`](src/Streamer.Api/Program.cs#L25-L29) |
| 3. Implementar o acesso a dados utilizando o Entity Framework | O aluno utilizou utilizou o padrão repository para operações de acesso a dados? | Sim. Interfaces ficam no domínio e implementações ficam na infraestrutura. | [`IPlaylistRepository`](src/Streamer.Domain/Playlists/Repositories/IPlaylistRepository.cs#L5), [`IAssinaturaRepository`](src/Streamer.Domain/Assinaturas/Repositories/IAssinaturaRepository.cs#L5), [`PlaylistRepository`](src/Streamer.Infrastructure/Repositories/PlaylistRepository.cs#L8) |
| 3. Implementar o acesso a dados utilizando o Entity Framework | O aluno utilizou corretamente a injeção de dependência para o acesso ao dados? | Sim. Repositories, DbContext e serviços são registrados no container. | [`AdicionarInfraestruturaStreamer`](src/Streamer.Infrastructure/InjecaoDependencia.cs#L18-L35), [`Program.cs`](src/Streamer.Api/Program.cs#L14) |
| 4. Disponibilizar aplicativos Web no Microsoft Azure | O aluno demonstrou compreender o Microsoft Azure? | Conceitual. O projeto não usa Azure, mas documenta como ele seria usado em produção. | [Seção Azure](README.md#azure) |
| 4. Disponibilizar aplicativos Web no Microsoft Azure | O aluno demonstrou compreender os serviços de armazenamento de dados do Microsoft Azure? | Conceitual. Para arquivos estáticos/uploads, poderia ser usado Azure Blob Storage; para dados relacionais, Azure SQL Database. | [Seção Azure](README.md#azure) |
| 4. Disponibilizar aplicativos Web no Microsoft Azure | O aluno demonstrou compreender o serviço de SQL do Microsoft Azure? | Conceitual. O SQLite local poderia ser substituído por Azure SQL Database, trocando provider EF Core e connection string. | [Seção Azure](README.md#azure), [`UseSqlite atual`](src/Streamer.Infrastructure/InjecaoDependencia.cs#L23) |
| 4. Disponibilizar aplicativos Web no Microsoft Azure | O aluno demonstrou compreender o serviço de aplicativos web do Microsoft Azure? | Conceitual. A API e o frontend poderiam ser publicados separadamente em Azure App Service. | [Seção Azure](README.md#azure), [`Streamer.Api`](src/Streamer.Api/Streamer.Api.csproj), [`Streamer.Frontend`](src/Streamer.Frontend/Streamer.Frontend.csproj) |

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
