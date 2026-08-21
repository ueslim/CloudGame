# CloudGames

A complete online game store.

## Prerequisites

- **Docker Desktop** - [Download here](https://www.docker.com/products/docker-desktop/)

That's it! Docker will handle everything.

## How to run the project

### 1. Download the code
Download the project from the GitHub repository
Navigate to the project folder `cd CloudGames`

### 2. Run the project
`docker compose up` Wait a few minutes the first time, as it takes a bit longer. (it will download everything automatically).

### 3. Ready! Access:
- **Site**: http://localhost:4200

## Stopping the project
Press Ctrl+C in the terminal
Or run
`docker compose down` in the command line
Or press STOP in the Docker Desktop dashboard

## Tech Stack

### Frontend
- **Angular 18** - Web framework
- **TypeScript 5.5** - Programming language
- **Bootstrap 5.3** - CSS framework for design
- **RxJS 7.8** - Reactive programming
- **Auth0 JWT** - Authentication with tokens

### Backend
- **.NET 8** - Framework for APIs
- **C#** - Programming language
- **Entity Framework Core 9.0** - Database ORM
- **ASP.NET Core** - Web framework for REST APIs
- **Swagger/OpenAPI** - Automatic API documentation

### Database and Storage
- **SQL Server 2022** - Main database
- **Elasticsearch 8.11** - Search and indexing engine
- **Azurite** - Azure Storage emulator (queues and blobs)

### Infrastructure and DevOps
- **Docker & Docker Compose** - Containerization
- **Nginx** - Web server for the frontend
- **Prometheus** - Metrics collection
- **Serilog** - Structured logging system

### Architecture
- **Microservices** - 3 independent APIs (Users, Games, Payments)
- **Clean Architecture** - Layer separation (Domain, Application, Infrastructure)
- **Event Sourcing** - Event storage
- **Health Checks** - Service health monitoring

### Kubernetes Architecture
The application is orchestrated in a Kubernetes cluster, ensuring that each component (APIs, Frontend, and Infrastructure) runs in isolated and scalable pods. Cluster Components:
- **Frontend** - User interface accessible externally.
- **Microservices** - users-api, games-api, payments-api, and bff-orders.
- **Stateful Resources** - SQL Server, Elasticsearch, and RabbitMQ running as internal cluster services.

### Below are the diagrams required for this step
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


