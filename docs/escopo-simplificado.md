# Streamer - Escopo Simplificado do Projeto

## 1. Objetivo

Desenvolver uma aplicação web simples de streaming de música para fins escolares, usando ASP.NET Core Web API no backend e um frontend simples em ASP.NET MVC ou Angular.

O sistema terá como foco principal:

- listar bandas, álbuns e músicas;
- permitir criação de conta e login;
- permitir escolha de um plano de assinatura;
- simular autorização de pagamento;
- permitir criação de playlists;
- permitir favoritar músicas e bandas;
- permitir busca por bandas e músicas.

O projeto não terá integração real com meios de pagamento. Toda autorização de transação será feita por mock.

## 2. Decisões de Escopo

Para manter o projeto simples e adequado ao contexto escolar:

- O login poderá ser implementado com autenticação simples por token JWT ou sessão.
- O pagamento será apenas uma simulação.
- O sistema não tocará músicas de verdade.
- O sistema não terá upload de arquivos de áudio.
- O sistema não terá cobrança real.
- O sistema não enviará e-mails reais.
- As notificações serão registradas no banco ou exibidas na interface.
- A busca será feita usando consultas no banco com filtros por nome.
- O banco de dados padrão do projeto será SQLite, por ser simples e não exigir servidor instalado.

## 3. Perfis de Uso

### Usuário não logado

Pode:

- visualizar bandas;
- visualizar álbuns;
- visualizar músicas;
- buscar bandas e músicas;
- criar conta;
- fazer login.

Não pode:

- criar playlist;
- favoritar músicas ou bandas;
- contratar assinatura;
- acessar funcionalidades da conta.

### Usuário logado sem assinatura ativa

Pode:

- visualizar e buscar bandas, álbuns e músicas;
- criar playlists;
- adicionar músicas às playlists;
- favoritar músicas e bandas;
- escolher um plano;
- tentar realizar pagamento.

### Usuário logado com assinatura ativa

Pode:

- usar todas as funcionalidades do usuário logado;
- visualizar que sua assinatura está ativa.

## 4. Regras de Pagamento Mockado

O módulo de transação será uma simulação simples.

### Entrada da transação

Uma tentativa de pagamento terá:

- usuário;
- plano escolhido;
- valor;
- data da tentativa;
- status.

### Resultado da autorização

A autorização poderá retornar:

- `Autorizada`;
- `Negada`.

### Regra simples sugerida

Para facilitar testes e demonstração:

- se o valor do plano for maior que zero e o cartão mockado terminar com número par, a compra será autorizada;
- se o cartão mockado terminar com número ímpar, a compra será negada;
- se o usuário não estiver logado, a transação não será permitida.

Exemplos:

- cartão `1111 1111 1111 2222`: autorizado;
- cartão `1111 1111 1111 3333`: negado.

Não é necessário armazenar dados reais de cartão. O sistema pode receber apenas um campo `NumeroCartaoMock` para simulação.

## 5. Notificações

Após uma tentativa de pagamento, o sistema deverá registrar uma notificação simples.

### Compra autorizada

Mensagem para o usuário:

`Sua assinatura foi ativada com sucesso.`

Mensagem administrativa:

`Pagamento autorizado para o plano escolhido.`

### Compra negada

Mensagem para o usuário:

`Não foi possível autorizar o pagamento.`

Mensagem administrativa:

`Pagamento negado para o plano escolhido.`

As notificações podem ser salvas em uma tabela `Notifications` ou apenas retornadas pela API.

## 6. Funcionalidades

### 6.1 Cadastro de conta

O usuário deverá informar:

- nome;
- e-mail;
- senha.

O sistema deverá:

- validar se o e-mail já existe;
- criar a conta;
- permitir login posterior.

### 6.2 Login

O usuário deverá informar:

- e-mail;
- senha.

O sistema deverá:

- validar as credenciais;
- retornar um token ou criar uma sessão;
- permitir acesso às funcionalidades protegidas.

### 6.3 Planos de assinatura

O sistema deverá ter planos cadastrados.

Exemplo:

- gratuito;
- individual;
- premium.

O usuário logado poderá escolher um plano e tentar pagar.

### 6.4 Transação

O usuário logado poderá tentar contratar um plano.

O sistema deverá:

- criar uma tentativa de transação;
- chamar o serviço mockado de pagamento;
- registrar se a compra foi autorizada ou negada;
- ativar a assinatura se a compra for autorizada;
- gerar notificação.

### 6.5 Bandas

O sistema deverá permitir:

- listar bandas;
- visualizar detalhes de uma banda;
- relacionar bandas com álbuns e músicas.

### 6.6 Álbuns

O sistema deverá permitir:

- listar álbuns;
- visualizar detalhes de um álbum;
- relacionar álbuns com bandas e músicas.

### 6.7 Músicas

O sistema deverá permitir:

- listar músicas;
- visualizar detalhes de uma música;
- relacionar músicas com bandas e álbuns.

### 6.8 Playlists

O usuário logado poderá:

- criar playlist;
- listar suas playlists;
- adicionar músicas à playlist;
- remover músicas da playlist.

### 6.9 Favoritos

O usuário logado poderá:

- favoritar músicas;
- remover músicas dos favoritos;
- favoritar bandas;
- remover bandas dos favoritos;
- listar seus favoritos.

### 6.10 Busca

O usuário poderá buscar:

- bandas por nome;
- músicas por título.

A busca deverá ser simples, usando filtros no banco de dados.

Exemplo:

`GET /api/search?term=metal`

## 7. Arquitetura

O projeto deverá ser dividido em camadas.

### Camada de apresentação

Responsável pela interface com o usuário.

Pode ser:

- ASP.NET MVC;
- Angular.

### Camada de API

Responsável pelos endpoints HTTP.

Exemplo:

- `AuthController`;
- `BandsController`;
- `AlbumsController`;
- `SongsController`;
- `PlaylistsController`;
- `FavoritesController`;
- `SubscriptionsController`;
- `TransactionsController`;
- `SearchController`.

### Camada de aplicação/serviços

Responsável pelos casos de uso.

Exemplo:

- criar conta;
- autenticar usuário;
- contratar plano;
- autorizar pagamento;
- criar playlist;
- favoritar música.

### Camada de domínio

Responsável pelas entidades e regras de negócio.

Exemplo:

- `User`;
- `Band`;
- `Album`;
- `Song`;
- `Playlist`;
- `SubscriptionPlan`;
- `Subscription`;
- `PaymentTransaction`;
- `Notification`.

### Camada de acesso a dados

Responsável pelo Entity Framework Core, migrations e repositories.

O projeto usará Entity Framework Core com SQLite.

Connection string sugerida:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Data Source=streamer.db"
  }
}
```

Pacotes sugeridos:

- `Microsoft.EntityFrameworkCore.Sqlite`;
- `Microsoft.EntityFrameworkCore.Design`.

## 8. Entidades Sugeridas

### User

- Id;
- Name;
- Email;
- PasswordHash;
- CreatedAt.

### Band

- Id;
- Name;
- Description.

### Album

- Id;
- Title;
- ReleaseYear;
- BandId.

### Song

- Id;
- Title;
- DurationInSeconds;
- BandId;
- AlbumId.

### Playlist

- Id;
- Name;
- UserId;
- CreatedAt.

### PlaylistSong

- PlaylistId;
- SongId.

### FavoriteSong

- UserId;
- SongId.

### FavoriteBand

- UserId;
- BandId.

### SubscriptionPlan

- Id;
- Name;
- Price;
- Description.

### Subscription

- Id;
- UserId;
- SubscriptionPlanId;
- IsActive;
- StartedAt;
- EndedAt.

### PaymentTransaction

- Id;
- UserId;
- SubscriptionPlanId;
- Amount;
- MockCardNumber;
- Status;
- CreatedAt.

### Notification

- Id;
- UserId;
- Message;
- CreatedAt;
- ReadAt.

## 9. Endpoints Sugeridos

### Autenticação

- `POST /api/auth/register`
- `POST /api/auth/login`

### Bandas

- `GET /api/bands`
- `GET /api/bands/{id}`

### Álbuns

- `GET /api/albums`
- `GET /api/albums/{id}`

### Músicas

- `GET /api/songs`
- `GET /api/songs/{id}`

### Busca

- `GET /api/search?term={term}`

### Playlists

- `GET /api/playlists`
- `POST /api/playlists`
- `POST /api/playlists/{playlistId}/songs/{songId}`
- `DELETE /api/playlists/{playlistId}/songs/{songId}`

### Favoritos

- `GET /api/favorites/songs`
- `POST /api/favorites/songs/{songId}`
- `DELETE /api/favorites/songs/{songId}`
- `GET /api/favorites/bands`
- `POST /api/favorites/bands/{bandId}`
- `DELETE /api/favorites/bands/{bandId}`

### Assinaturas e transações

- `GET /api/subscription-plans`
- `POST /api/subscriptions/subscribe`
- `GET /api/transactions`

## 10. Testes Unitários Sugeridos

Testes mínimos:

- deve criar usuário com e-mail válido;
- não deve criar usuário com e-mail duplicado;
- deve autenticar usuário com senha correta;
- deve negar login com senha incorreta;
- deve autorizar pagamento com cartão mockado terminado em número par;
- deve negar pagamento com cartão mockado terminado em número ímpar;
- deve ativar assinatura quando pagamento for autorizado;
- não deve ativar assinatura quando pagamento for negado;
- deve criar playlist para usuário logado;
- deve favoritar música para usuário logado;
- deve buscar músicas por título;
- deve buscar bandas por nome.

## 11. Azure

O projeto não usará nenhum serviço real do Microsoft Azure.

Para atender ao critério escolar de Azure, a documentação deverá apenas explicar como seria uma publicação em ambiente real.

A explicação poderá mencionar:

- publicação da aplicação em Azure App Service;
- substituição do SQLite por Azure SQL Database em produção;
- configuração de connection string no Azure;
- execução das migrations no banco de produção;
- acesso à API publicada por uma URL do Azure.

Durante o desenvolvimento escolar, o projeto usará apenas SQLite local para simplificar a execução. Não será necessário criar conta no Azure, publicar aplicação, contratar banco, configurar App Service ou executar deploy real.

Em um ambiente real de produção no Azure, o SQLite poderia ser substituído por Azure SQL Database, mantendo a arquitetura com Entity Framework Core e alterando o provider e a connection string.

## 12. Critérios de Entrega

O projeto será considerado adequado se demonstrar:

- backend em ASP.NET Core Web API;
- frontend simples em MVC ou Angular;
- arquitetura em camadas;
- EF Core com SQLite e migrations;
- repositories e injeção de dependência;
- cadastro e login;
- listagem de bandas, álbuns e músicas;
- playlist;
- favoritos;
- busca;
- assinatura;
- transação mockada;
- testes unitários;
- documentação básica de execução local;
- explicação conceitual de como seria o uso do Azure em produção.
