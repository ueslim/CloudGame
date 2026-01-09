# CloudGames

Uma loja de jogos online completa.

## O que você precisa ter instalado

- **Docker Desktop** - [Baixar aqui](https://www.docker.com/products/docker-desktop/)

Só isso! O Docker vai cuidar de tudo.

## Como rodar o projeto

### 1. Baixar o código
Baixar o projeto do repositorio do GitHub
Acessar a pasta do projeto cd CloudGames

### 2. Rodar o projeto
docker compose up Aguarde alguns minutos na primeira vez demora um pouco mais. (vai baixar tudo automaticamente).

### 3. Pronto! Acesse:
- **Site**: http://localhost:4200

## Parar o projeto
Pressione Ctrl+C no terminal
Ou rode
docker compose down na linha de comando
Ou pressione STOP no painel do Docker Desktop

## Tecnologias usadas

### Frontend
- **Angular 18** - Framework web
- **TypeScript 5.5** - Linguagem de programação
- **Bootstrap 5.3** - Framework CSS para design
- **RxJS 7.8** - Programação reativa
- **Auth0 JWT** - Autenticação com tokens

### Backend
- **.NET 8** - Framework para APIs
- **C#** - Linguagem de programação
- **Entity Framework Core 9.0** - ORM para banco de dados
- **ASP.NET Core** - Framework web para APIs REST
- **Swagger/OpenAPI** - Documentação automática das APIs

### Banco de Dados e Storage
- **SQL Server 2022** - Banco de dados principal
- **Elasticsearch 8.11** - Motor de busca e indexação
- **Azurite** - Emulador do Azure Storage (filas e blobs)

### Infraestrutura e DevOps
- **Docker & Docker Compose** - Containerização
- **Nginx** - Servidor web para o frontend
- **Prometheus** - Coleta de métricas
- **Serilog** - Sistema de logs estruturados

### Arquitetura
- **Microserviços** - 3 APIs independentes (Users, Games, Payments)
- **Clean Architecture** - Separação em camadas (Domain, Application, Infrastructure)
- **Event Sourcing** - Armazenamento de eventos
- **Health Checks** - Monitoramento de saúde dos serviços

### Arquitetura no Kubernetes
A aplicação é orquestrada em um cluster Kubernetes, garantindo que cada componente (APIs, Frontend e Infraestrutura) rode em pods isolados e escaláveis. Componentes do Cluster:
- **Frontend** - Interface do usuário acessível externamente.
- **Microservices**- users-api, games-api, payments-api e bff-orders.
- **Stateful Resources**- SQL Server, Elasticsearch e RabbitMQ rodando como serviços internos do cluster.

### Abaixo os diagramas requisitados nesta etapa
<div align="center">
  <figure>
    <img width="435" height="481" alt="DiagramaArquitetura" src="https://github.com/user-attachments/assets/86f3f1cc-6c27-4107-b064-588f752a8a4d" />
  </br>
    <figcaption>Figura 1: Diagrama Arquitetura</figcaption>
  </figure>
</div>
  </br>
<div align="center">
  <figure>
    <img width="654" height="737" alt="Fluxo-Compra" src="https://github.com/user-attachments/assets/d95fa9a4-c9ee-4639-8d89-e2c88b3d53f2" />
  </br>
    <figcaption>Figura 2: Fluxo de Compra</figcaption>
  </figure>
</div>
  </br>
<div align="center">
  <figure>
    <img width="416" height="489" alt="Diagrama-Observabilidade-Kubernetes-C4" src="https://github.com/user-attachments/assets/2e4086ef-09cf-4773-9c2e-a72fdb0d6b1d" />
      </br>
    <figcaption>Figura 3: Diagrama de Observalibidade, Kubernetes e C4 Containers</figcaption>
  </figure>
</div>


