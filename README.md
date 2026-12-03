# 🛒 Transflower Retail Store

### AI-Enabled E-Commerce Platform | Forward Deployed Engineering Capstone

> **Understand the business. Design the solution. Build it. Test it. Deploy it. Improve it.**

Transflower Retail Store is an AI-enabled online shopping solution developed as a practical engineering project under the **Transflower Acceleration Program (TAP)**.

The project simulates a real-world electronics retail business and demonstrates how software engineers can transform business problems into working digital solutions using modern application development, cloud engineering and AI technologies.

This is not just a CRUD application. It is an end-to-end product engineering journey.


## 🎯 Project Vision

The objective is to build a digital retail platform that enables customers to discover products, compare alternatives, purchase items, track orders and receive intelligent shopping assistance.

The platform also helps store administrators manage products, inventory, orders and business operations.

Our engineering approach follows the **Forward Deployed Engineer (FDE)** mindset:

- Understand the customer's business.
- Identify real-world problems.
- Design suitable technical solutions.
- Build working application features.
- Integrate existing systems and services.
- Test functionality, security and reliability.
- Deploy the solution to the cloud.
- Observe actual usage and continuously improve.

## 🏢 Business Scenario

Transflower Retail Store is an electronics retailer selling:

- Laptops and desktops
- Smartphones and tablets
- Computer accessories
- Networking equipment
- Printers and peripherals

The store initially depends on spreadsheets, phone calls, WhatsApp messages and manual registers for business operations.

### Business challenges

1. Customers struggle to discover suitable products.
2. Product inventory is maintained manually.
3. Online orders are difficult to manage.
4. Customers cannot easily track orders.
5. Customer support repeatedly answers common questions.
6. Store owners lack consolidated sales information.
7. Product recommendations are mostly manual.
8. Business operations need better automation.

### Proposed solution

Build an integrated ecommerce platform with intelligent search, AI-powered recommendations, customer support, order management and operational dashboards.


## 🏗️ Solution Architecture

The project follows a **Modular Monolith Architecture** initially, with clearly separated business capabilities.

```
                   Customer / Admin
                          |
                          v
                Web Application / React
                          |
                          v
                 ASP.NET Core API
                          |
          +---------------+----------------+
          |               |                |
          v               v                v
      Identity         Commerce        AI Orchestrator
          |               |                |
          |          +----+-----+      +---+----------+
          |          |          |      |              |
          v          v          v      v              v
       MySQL      Catalog     Orders  RAG          AI Agents
                    |           |
                    v           v
                 Inventory   Payments
                                |
                                v
                         RabbitMQ / Outbox
                                |
                                v
                         Background Worker

                  Redis Distributed Cache

                  Azure Cloud Infrastructure
```

### Architecture principles

- Business logic remains independent of UI technology.
- Domain rules are implemented in application and domain layers.
- MySQL is the source of truth for commerce data.
- Redis is used for suitable caching scenarios.
- RabbitMQ supports asynchronous communication.
- Transactional Outbox supports reliable event publishing.
- AI services use approved application tools.
- Authorization is enforced by the application, not delegated to an LLM.
- Application and AI failures are handled independently.



## 🧩 Functional Modules

| Module                    | Description                                      |
| ------------------------- | ------------------------------------------------ |
| Identity & Authentication | Registration, login, roles and authorization     |
| Product Catalogue         | Product listing, details, categories and filters |
| Inventory Management      | Stock levels, adjustments and alerts             |
| Shopping Cart             | Customer-specific persistent cart                |
| Checkout                  | Shipping details and order creation              |
| Order Management          | Order history and administrative processing      |
| Payment Integration       | Payment initiation and status handling           |
| Fulfilment                | Packing, shipping and order tracking             |
| Product Search            | Keyword and natural-language search              |
| Recommendations           | Relevant product and accessory suggestions       |
| AI Shopping Assistant     | Conversational product discovery                 |
| Customer Support          | RAG-based policy and FAQ assistance              |
| Agentic Workflows         | Coordinated AI tasks and approval workflows      |
| Sales Analytics           | Business reporting and insights                  |
| Monitoring                | Logs, metrics, traces and health checks          |



## 🤖 AI Engineering Capabilities

The platform explores practical AI engineering beyond simple chatbot integration.

### 1. Intelligent Product Search

Customers can express requirements naturally.

Example:

```
Find a laptop for programming
under ₹70,000 with 16GB RAM.
```

The system translates the request into validated catalogue filters and retrieves matching products.

### 2. AI Product Recommendations

Recommend products based on:

- Customer requirements
- Product categories
- Product attributes
- Purchase patterns
- Related accessories

### 3. AI Shopping Assistant

The assistant helps customers:

- Discover products.
- Compare alternatives.
- Understand product specifications.
- Find compatible accessories.
- Navigate shopping workflows.

### 4. RAG Customer Support

Retrieval-Augmented Generation (RAG) provides answers grounded in approved store knowledge:

- Return policies
- Warranty policies
- Delivery policies
- Payment FAQs
- Product documentation

Live order and payment information must come from authorized application APIs, not from static knowledge documents.

### 5. Multi-Agent Engineering

The project explores specialized AI agents:

- Retail Coordinator
- Product Expert
- Shopping Advisor
- Customer Support Agent
- Order Intelligence Agent

AI agents coordinate tasks, but the application remains responsible for business validation, authorization and consequential operations.

## 🛠️ Technology Stack

| Layer                 | Technology                                        |
| --------------------- | ------------------------------------------------- |
| Backend               | C#, ASP.NET Core Web API / MVC                    |
| Frontend              | Razor / Bootstrap / React                         |
| Database              | MySQL 8                                           |
| ORM                   | Entity Framework Core                             |
| Authentication        | ASP.NET Core Identity                             |
| Caching               | Redis                                             |
| Messaging             | RabbitMQ                                          |
| AI Integration        | LLM APIs, tool calling                            |
| AI Retrieval          | RAG, embeddings, vector search where justified    |
| Background Processing | .NET Worker Service                               |
| Unit Testing          | xUnit                                             |
| Integration Testing   | WebApplicationFactory                             |
| Browser Automation    | Playwright                                        |
| AI Evaluation         | Python, pytest, Ragas / DeepEval where applicable |
| Containerization      | Docker                                            |
| Cloud                 | Microsoft Azure                                   |
| Observability         | OpenTelemetry, Application Insights               |

Technology choices may evolve as the project requirements and engineering decisions mature.



## 📁 Suggested Repository Structure

```
TransflowerRetailStore/
│
├── src/
│   │
│   ├── TransflowerShop.Web/
│   │   └── MVC / Razor frontend
│   │
│   ├── TransflowerShop.Api/
│   │   └── REST API endpoints
│   │
│   ├── TransflowerShop.Domain/
│   │   └── Entities and business rules
│   │
│   ├── TransflowerShop.Application/
│   │   └── Use cases and services
│   │
│   ├── TransflowerShop.Infrastructure/
│   │   └── EF Core, MySQL, Redis and messaging
│   │
│   ├── TransflowerShop.AI/
│   │   └── AI orchestration, RAG and tools
│   │
│   └── TransflowerShop.Worker/
│       └── Background processing
│
├── tests/
│   │
│   ├── TransflowerShop.UnitTests/
│   ├── TransflowerShop.IntegrationTests/
│   ├── TransflowerShop.E2ETests/
│   └── TransflowerShop.AIEvaluation/
│
├── database/
│   ├── migrations/
│   └── scripts/
│
├── docs/
│   ├── requirements/
│   ├── architecture/
│   ├── diagrams/
│   ├── api/
│   ├── testing/
│   └── deployment/
│
├── deployment/
│   ├── Dockerfile
│   └── compose.yaml
│
├── README.md
└── .gitignore
```

The folders represent the proposed organization. Create each project as the implementation evolves.

## 🚀 Getting Started

### Prerequisites

Install the following tools:

- .NET 10 SDK
- Visual Studio Code or Visual Studio
- MySQL 8
- Git
- Docker Desktop
- Postman
- Node.js (if working with React)
- Python (for AI evaluation and automation labs)

### 1. Clone the repository

```
git clone <repository-url>

cd TransflowerRetailStore
```

Replace `<repository-url>` with the actual Git repository URL.

### 2. Create the solution

```
dotnet new sln -n TransflowerShop

dotnet new mvc -n TransflowerShop.Web

dotnet new webapi -n TransflowerShop.Api

dotnet new classlib -n TransflowerShop.Domain

dotnet new classlib -n TransflowerShop.Application

dotnet new classlib -n TransflowerShop.Infrastructure

dotnet new worker -n TransflowerShop.Worker
```

Add projects to the solution:

```
dotnet sln add src/TransflowerShop.Web

dotnet sln add src/TransflowerShop.Api

dotnet sln add src/TransflowerShop.Domain

dotnet sln add src/TransflowerShop.Application

dotnet sln add src/TransflowerShop.Infrastructure

dotnet sln add src/TransflowerShop.Worker
```

Adjust project paths if your repository structure differs.

### 3. Configure the database

Create a MySQL database:

```
CREATE DATABASE transflower_shop;
```

Configure your connection string through local development configuration or environment variables.

Example development-only configuration:

```
{
  "ConnectionStrings": {
    "ShopDb": "Server=localhost;Database=transflower_shop;User=root;Password=YOUR_LOCAL_PASSWORD;"
  }
}
```

Never commit real passwords, API keys or production credentials.

### 4. Restore and build

```
dotnet restore

dotnet build
```

### 5. Run the application

```
dotnet run --project src/TransflowerShop.Web
```

Run the API separately:

```
dotnet run --project src/TransflowerShop.Api
```

Use the actual launch profiles and URLs configured in the projects.


## 🧪 Testing Strategy

Testing is an essential part of the engineering lifecycle.

| Testing layer       | Purpose                                       |
| ------------------- | --------------------------------------------- |
| Unit Testing        | Validate individual business rules            |
| Integration Testing | Validate database and API interactions        |
| API Testing         | Validate endpoint behavior                    |
| E2E Testing         | Validate complete customer journeys           |
| Security Testing    | Validate authorization and data protection    |
| AI Evaluation       | Validate correctness, relevance and grounding |
| Performance Testing | Validate behavior under load                  |

Run .NET tests:

```
dotnet test
```

Run Python evaluation tests:

```
pytest
```

Run Playwright tests according to the configured project test scripts.

### Important test scenarios

- Invalid login credentials.
- Unauthorized order access.
- Negative product quantities.
- Insufficient inventory.
- Concurrent purchase of the last available product.
- Duplicate checkout requests.
- Payment timeout.
- Duplicate RabbitMQ messages.
- AI prompt injection.
- Hallucinated product recommendations.
- LLM provider outage.
- Database connectivity failure.

## ☁️ Deployment Strategy

The project targets container-based cloud deployment.

```
Developer
   |
   v
Git Repository
   |
   v
CI/CD Pipeline
   |
   v
Build and Test
   |
   v
Docker Image
   |
   v
Azure Container Registry
   |
   v
Azure Container Apps
   |
   +------ Azure Database for MySQL
   |
   +------ Redis
   |
   +------ Messaging Infrastructure
   |
   +------ AI Provider
   |
   v
Monitoring and Observability
```

Production deployment includes:

- Secure configuration management.
- Managed identities and secret storage.
- Database migrations with controlled release procedures.
- HTTPS.
- Health checks.
- Monitoring and alerts.
- Backup and restoration testing.
- Release verification and rollback planning.

## 👨‍💻 Forward Deployed Engineering Approach

This project is developed using an FDE-oriented lifecycle.

| Phase     | Activity                     | Deliverable          |
| --------- | ---------------------------- | -------------------- |
| Discover  | Understand customer problems | Requirements         |
| Design    | Model the solution           | HLD and LLD          |
| Build     | Implement features           | Source code          |
| Integrate | Connect services             | Working integrations |
| Test      | Validate behavior            | Test reports         |
| Deploy    | Publish application          | Running solution     |
| Observe   | Monitor production           | Operational insights |
| Improve   | Use feedback                 | Updated product      |

### Engineering principles

1. Understand the problem before writing code.
2. Fundamentals before frameworks.
3. Design before implementation.
4. Business rules before AI automation.
5. Security and testing are not optional.
6. AI-generated code must be reviewed and validated.
7. Deployment is part of engineering, not an afterthought.
8. Customer value is the ultimate measure of success.


## 🎓 Transflower Acceleration Program (TAP)

Transflower Retail Store is a practical capstone project for students learning full-stack development, AI engineering and Forward Deployed Engineering.

Students work on individual customer problems while contributing to a common business solution.

### Individual student responsibilities

Each student must:

1. Conduct customer discovery.
2. Write a problem statement.
3. Define requirements and acceptance criteria.
4. Design the solution.
5. Implement the feature.
6. Write and execute tests.
7. Document the solution.
8. Deploy the application or assigned feature.
9. Demonstrate the solution to the customer.

### Student assessment

| Assessment area                 | Weight   |
| ------------------------------- | -------- |
| Customer understanding          | 15%      |
| Problem analysis                | 10%      |
| Architecture and design         | 15%      |
| Implementation                  | 20%      |
| Testing and debugging           | 15%      |
| Security and reliability        | 10%      |
| Deployment                      | 5%       |
| Communication and demonstration | 10%      |
| **Total**                       | **100%** |

The objective is to develop engineers who can independently understand, build and deliver working software solutions.


## 📈 Project Roadmap

### Release 1 — Core Commerce

- User registration and authentication
- Product catalogue
- Product search and filters
- Shopping cart
- Checkout
- Order management
- Inventory management
- Admin dashboard

### Release 2 — AI-Enabled Commerce

- Natural-language product search
- AI product recommendations
- Shopping assistant
- RAG customer support
- Tool calling
- Multi-agent coordination
- Durable shopping workflows
- Customer approval workflow

### Release 3 — Enterprise Readiness

- Automated testing pipeline
- Security validation
- Docker deployment
- Cloud infrastructure
- CI/CD automation
- Monitoring and observability
- Backup and recovery
- Customer acceptance and handover



## 🤝 Contribution Guidelines

Students and contributors should follow these guidelines:

1. Understand the assigned customer problem.
2. Create a feature branch.
3. Follow the established project architecture.
4. Write meaningful commit messages.
5. Include relevant unit and integration tests.
6. Update API and technical documentation.
7. Submit a pull request.
8. Explain the engineering decisions during review.

Suggested branch naming:

```
feature/product-catalog
feature/inventory-management
feature/ai-shopping-assistant
bugfix/checkout-validation
```


## 📚 Learning Outcomes

By completing this project, students should gain practical experience in:

- Full-stack application development.
- REST API design.
- Object-oriented programming.
- SOLID principles.
- Database modelling and transactions.
- Authentication and authorization.
- Event-driven architecture.
- AI integration and RAG.
- Agentic workflow engineering.
- Automated testing.
- Docker and cloud deployment.
- Production observability.
- Customer communication.
- End-to-end solution ownership.



## 👨‍🏫 Mentor's Message

> "Dear students, this is not just another application development exercise. This is your opportunity to experience how real software solutions are built."
>
> "A customer does not come to you asking for a controller, repository, database table or React component. A customer comes with a business problem."
>
> "Your responsibility is to understand that problem, think like an engineer, design a solution, implement it, test it and deploy it."
>
> "Do not just learn how to use AI. Learn how to build reliable solutions with AI."
>
> "Technology is your tool. Problem-solving is your skill. Customer confidence is your responsibility."

**— Transflower Mentor**



### Project Identity

**Project:** Transflower Retail Store\
**Program:** Transflower Acceleration Program (TAP)\
**Engineering Model:** Forward Deployed Engineering\
**Project Type:** AI-Enabled E-Commerce Platform\
**Primary Goal:** Build, deploy and continuously improve a real-world business solution.


*Learn. Apply. Build. Test. Deploy. Improve.*\
*Transflower Learning — Engineering Beyond Code.*

**Suggested GitHub repository description:**

> AI-enabled ecommerce platform built with ASP.NET Core, C#, MySQL, React and AI agents. A Transflower TAP capstone project demonstrating Forward Deployed Engineering from customer discovery to cloud deployment.