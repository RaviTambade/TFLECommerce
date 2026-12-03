# **TAP FDE Journey — Week 6**

# **Mission 24: Cloud Deployment, DevOps and Customer Handover**



Final implementation week

Production delivery



**Theme: Take the application from a developer's laptop to a running customer environment.**

Dear students,

For five weeks, we have been building the Transflower Retail Store.

We understood the business, designed the solution, implemented commerce, introduced AI agents, created workflows and tested the application.

Now the store owner asks:

> "Everything works on your laptop. How will my customers access this application from anywhere?"

This is the moment when software development becomes solution delivery.

A Forward Deployed Engineer does not stop after writing code. The engineer takes responsibility for deployment, operational readiness, customer acceptance and handover.

## **1. What will we deploy?**

[Redora Tech | Premium Software Company & Digital Solutions](https://images.openai.com/static-rsc-4/x8zHyfdYpXT-epjAG14SkJBynvP9X-rd7rzwMcch7h2XQjPCcTILlD2QUVqUJ54FINtFXlibGojt4VhY6TW1KjPsae_7BrE3cpcU2vM1cW1lUTsXNzIfAZh-JskW8yomH3xL3EBLJEyQQ3zgEaTJlLhoQi3_mKRqD5L_4VFYBmY?purpose=inline)

[Four Zero Soft — Engineering Intelligent Systems for Scalable Businesses](https://images.openai.com/static-rsc-4/Vuh4fwCuL2HGReF5iXvJA9WRoPB4RgH5eQ7bMsNzBa0uX3OV40yoMg9Jt8WQmgFMrYGQ4YERBciivXn3sKG-EuTBN8kynhSVrOJjCejz4gzK1TDVQIr17pmH1gnKOYePbirHYh3lCSgl4Ze7-ZSbkT1hTKsUPiG8zQVOqoalTgg?purpose=inline)

[Application Insights Dashboard instellen en aanpassen - Azure Monitor | Microsoft Learn](https://images.openai.com/static-rsc-4/HrbBNLXQlmRJvqlHXAtEYE9T38jwgv4SI-9Eyy1s23riQmybHO-L74B8KADfeglUUuiUXibt5Ymq432IFPDcjnyd1fEtH8yd33EjBG1gn3gMpzc3kwevc5sisbCfvSIQZer0d9UXP8JGlUHL45_BE4tg1hZtY2UyNy4Yex29Bds?purpose=inline)

10

Our deployment includes:

| Component           | Responsibility                |
| ------------------- | ----------------------------- |
| TransflowerShop Web | MVC and customer experience   |
| ASP.NET Core APIs   | Business operations           |
| AI Orchestrator     | Shopping assistant and agents |
| MySQL               | Commerce data                 |
| Redis               | Distributed caching           |
| RabbitMQ            | Background messaging          |
| Background Worker   | Outbox and event processing   |
| AI Provider         | LLM inference                 |
| Monitoring          | Logs, metrics and traces      |

Our target architecture:

**Customer Browser / Mobile**

HTTPS

**Azure Container Apps**

Web + API + AI Orchestrator + Worker

**Azure Database for MySQL**

Persistent commerce data

**Redis**

Distributed cache

**RabbitMQ**

Messaging infrastructure

**LLM Provider**

AI inference

**Azure Monitor + Application Insights**

Logs · Metrics · Traces · Alerts

We will use managed services where practical rather than operating every infrastructure component ourselves. RabbitMQ can be provided through a suitable managed service or operated separately with a production-grade deployment strategy.

# **2. Day 1 — Containerize the application with Docker**

Day 1

First, understand the problem.

On the developer's laptop, the application works because the developer has:

- .NET SDK installed.
- MySQL installed.
- RabbitMQ installed.
- Development configuration.
- Local certificates.
- Environment variables.

The customer's server may not have these dependencies.

Docker packages an application and its runtime dependencies into a container image.

### **Step 1: Create a Dockerfile**

Inside the ASP.NET Core project:

```
# Build stage
FROM mcr.microsoft.com/dotnet/sdk:10.0 AS build

WORKDIR /src

COPY ["TransflowerShop.csproj", "./"]

RUN dotnet restore "TransflowerShop.csproj"

COPY . .

RUN dotnet publish \
    "TransflowerShop.csproj" \
    -c Release \
    -o /app/publish \
    /p:UseAppHost=false

# Runtime stage
FROM mcr.microsoft.com/dotnet/aspnet:10.0 AS final

WORKDIR /app

COPY --from=build /app/publish .

ENV ASPNETCORE_HTTP_PORTS=8080

EXPOSE 8080

ENTRYPOINT ["dotnet", "TransflowerShop.dll"]
```

This is a basic multi-stage Dockerfile. The application should run as a non-root user in production, and the final image should include only the required runtime files.

### **Step 2: Build the Docker image**

From the project directory:

```
docker build -t transflower-shop:1.0 .
```

### **Step 3: Run the container**

```
docker run -d \
  --name transflower-shop \
  -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Production \
  transflower-shop:1.0
```

Open:

```
http://localhost:8080
```

The application is now running inside a container.

### **Step 4: Understand Docker concepts**

| Concept    | Meaning                            |
| ---------- | ---------------------------------- |
| Dockerfile | Instructions for building an image |
| Image      | Packaged application artifact      |
| Container  | Running instance of an image       |
| Volume     | Persistent storage                 |
| Network    | Communication between containers   |
| Registry   | Storage for container images       |

**Mentor question:** If we delete a MySQL container, what happens to the database?

If data is stored only inside the container's writable layer, it can be lost. Database persistence requires durable storage, backups and a tested restoration process.

### **Step 5: Run the local infrastructure using Docker Compose**

Create `compose.yaml` in the solution's deployment folder.

```
services:

  mysql:
    image: mysql:8.4
    container_name: transflower-mysql
    environment:
      MYSQL_ROOT_PASSWORD: local_root_password
      MYSQL_DATABASE: transflower_shop
      MYSQL_USER: shopuser
      MYSQL_PASSWORD: local_dev_password
    ports:
      - "3306:3306"
    volumes:
      - mysql_data:/var/lib/mysql
    healthcheck:
      test:
        - CMD
        - mysqladmin
        - ping
        - -h
        - localhost
      interval: 10s
      timeout: 5s
      retries: 10

  rabbitmq:
    image: rabbitmq:4-management
    container_name: transflower-rabbitmq
    environment:
      RABBITMQ_DEFAULT_USER: appuser
      RABBITMQ_DEFAULT_PASS: local_dev_password
    ports:
      - "5672:5672"
      - "15672:15672"

volumes:
  mysql_data:
```

Start infrastructure:

```
docker compose up -d
```

Check containers:

```
docker compose ps
```

RabbitMQ management interface:

```
http://localhost:15672
```

For this local exercise, credentials are illustrative. Never use these credentials in a shared or production environment.

### **Step 6: Understand container communication**

Inside a container, `localhost` means that same container.

Therefore, your application container should connect to MySQL using the Compose service name:

```
Server=mysql;
Database=transflower_shop;
User=shopuser;
Password=local_dev_password;
```

This is an important networking concept.

```
ASP.NET Core Container
        |
        | DNS name: mysql
        v
MySQL Container
```

The same applies to RabbitMQ:

```
amqp://appuser:password@rabbitmq:5672
```

For production, use managed networking, private endpoints where appropriate and TLS-protected connections.

# **3. Day 2 — Deploy to Microsoft Azure**

Day 2

Now we move from local containers to cloud infrastructure.

Our target is Microsoft Azure.

We will use:

- Azure Container Registry (ACR).
- Azure Container Apps.
- Azure Database for MySQL.
- Azure Key Vault.
- Azure Monitor.

[Deploy Microservices to Azure Container Apps - Azure Architecture Center | Microsoft Learn](https://images.openai.com/static-rsc-4/nZtH0rXGeAbPBPES0iVS3GfVs3ChQMvxAcAgxbsZMejV5AzBldfekg8M3bqAlyto1O6NJ8nVhyni7KlFd1dVx9XhiBj0TXPv-OswX_-GlPAPlEHFklK-n4Y1jroVXjRMZa_uESApPCDDrvrU1Frr1aysTCqBTuogGXWQS_Z5Ths?purpose=inline)

[docs.microsoft.com](https://docs.microsoft.com/en-us/azure/architecture/example-scenario/serverless/microservices-with-container-apps?utm_source=chatgpt.com)

### **Step 1: Understand the deployment pipeline**

```
Developer Laptop
       |
       v
Git Repository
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
       v
Customer accesses application
```

### **Step 2: Create Azure resources**

Using Azure CLI, after logging in and selecting your subscription:

```
az login

az account set --subscription "<subscription-id>"

az group create \
  --name rg-transflower-shop \
  --location centralindia
```

Create an Azure Container Registry:

```
az acr create \
  --resource-group rg-transflower-shop \
  --name transflowershopregistry \
  --sku Basic
```

The registry name must be globally unique and follow Azure naming rules.

### **Step 3: Push the Docker image**

```
az acr login \
  --name transflowershopregistry
```

Tag the image:

```
docker tag transflower-shop:1.0 \
  transflowershopregistry.azurecr.io/transflower-shop:1.0
```

Push:

```
docker push \
  transflowershopregistry.azurecr.io/transflower-shop:1.0
```

Now the application image is available in the cloud registry.

### **Step 4: Deploy using Azure Container Apps**

Create an environment:

```
az containerapp env create \
  --name transflower-env \
  --resource-group rg-transflower-shop \
  --location centralindia
```

Create the container app after configuring the registry connection and an appropriate managed identity:

```
az containerapp create \
  --name transflower-web \
  --resource-group rg-transflower-shop \
  --environment transflower-env \
  --image transflowershopregistry.azurecr.io/transflower-shop:1.0 \
  --target-port 8080 \
  --ingress external \
  --min-replicas 1 \
  --max-replicas 3
```

The registry pull credentials or managed identity must be configured for the actual deployment. Do not assume the illustrative command alone establishes production-grade identity and networking.

### **Step 5: Deploy the database separately**

Use Azure Database for MySQL Flexible Server for managed relational database hosting.

Why not run MySQL in the same application container?

Because the database has a different lifecycle from the web application.

The application can be replaced or scaled independently. The database needs persistent storage, backups, controlled maintenance and recovery.

**Architecture principle: Application containers are replaceable. Business data must be durable.**

# **4. Day 3 — Configuration, secrets and deployment safety**

Day 3

The application runs in Azure. But how will it know:

- Which database to connect to?
- Which Redis instance to use?
- Where RabbitMQ is located?
- Which LLM provider endpoint to call?
- Which API credentials are required?

This is configuration management.

### **Step 1: Separate configuration from source code**

Our development configuration might look like this:

```
{
  "ConnectionStrings": {
    "ShopDb": "server=localhost;database=transflower_shop"
  },
  "AI": {
    "Provider": "ConfiguredProvider"
  }
}
```

Production values should be supplied through secure environment configuration or secret references.

For example:

```
ConnectionStrings__ShopDb
ConnectionStrings__Redis
Messaging__RabbitMq
AI__Endpoint
AI__ApiKey
```

ASP.NET Core supports the double underscore convention for nested configuration.

### **Step 2: Store secrets in Key Vault**

Azure Key Vault provides centralized management of application secrets.

Examples:

- Database passwords.
- LLM API keys.
- Payment provider credentials.
- Messaging credentials.
- Signing keys.

Use managed identities so that applications can access approved secrets without embedding credentials in code.

**Secret management flow**

Azure Container App

Managed Identity

Azure Key Vault

**Authorized secret access**

### **Step 3: Database migrations in production**

In development, we commonly execute:

```
dotnet ef database update
```

But production migration requires controlled deployment.

Recommended workflow:

1. Back up the database.
2. Review the migration.
3. Test migration against a production-like database.
4. Deploy the migration as a controlled one-time release job.
5. Verify schema compatibility.
6. Deploy the application.
7. Monitor for errors.

Avoid allowing every application replica to independently execute database migrations at startup.

For changes that cannot be deployed simultaneously with the old application version, use an expand-and-contract migration strategy.

### **Step 4: Health checks**

Create two health endpoints:

| Endpoint        | Purpose                 |
| --------------- | ----------------------- |
| `/health/live`  | Is the process running? |
| `/health/ready` | Can it serve requests?  |

A readiness check can verify essential dependencies such as MySQL. Be careful about making optional services such as an LLM provider determine the health of the entire commerce application.

The normal shopping experience should remain functional when AI services are unavailable.

# **5. Day 4 — CI/CD, monitoring and operational readiness**

Day 4

A professional team should not manually build and upload containers every time a developer changes a line of code.

We need Continuous Integration and Continuous Delivery.

## **Step 1: Understand CI/CD**

## **CI/CD pipeline**

1. Developer pushes code to Git.
2. Pipeline restores dependencies and builds the application.
3. Unit and integration tests execute.
4. Security and dependency checks execute.
5. Docker image is built and tagged.
6. Image is pushed to Azure Container Registry.
7. Deployment to staging occurs.
8. Acceptance tests and smoke tests run.
9. Production deployment requires release approval.

### **Step 2: Add CI workflow**

Create `.github/workflows/ci.yml`:

```
name: TransflowerShop CI

on:
  push:
    branches: [ main ]

  pull_request:
    branches: [ main ]

jobs:
  build-test:
    runs-on: ubuntu-latest

    steps:
      - name: Checkout
        uses: actions/checkout@v4

      - name: Setup .NET
        uses: actions/setup-dotnet@v4
        with:
          dotnet-version: '10.0.x'

      - name: Restore
        run: dotnet restore

      - name: Build
        run: dotnet build --no-restore

      - name: Test
        run: dotnet test --no-build
```

This is our starting CI pipeline. Production workflows should pin third-party actions to reviewed commit SHAs and use least-privilege permissions.

### **Step 3: Build and publish an image**

The next pipeline stage should:

- Build the Docker image.
- Generate a unique version tag.
- Push it to ACR.
- Record the image digest.
- Deploy the same immutable image to staging and production.

Do not use a mutable `latest` tag as the only release identifier.

### **Step 4: Introduce deployment approvals**

The production deployment should have a controlled approval process.

For example:

```
CI Build
   |
   v
Unit Tests
   |
   v
Integration Tests
   |
   v
Security Checks
   |
   v
Staging Deployment
   |
   v
Customer Acceptance
   |
   v
Release Approval
   |
   v
Production Deployment
```

### **Step 5: Configure monitoring**

Our production dashboard must track:

| Category    | Important signals                     |
| ----------- | ------------------------------------- |
| Application | Availability, error rate, p95 latency |
| Database    | Connections, query latency, storage   |
| Messaging   | Queue depth, failed messages          |
| AI          | Latency, token usage, cost            |
| Commerce    | Checkout success, failed orders       |
| Workflow    | Completion, failure, approval expiry  |

Configure alerts for important incidents, such as sustained checkout failures, unhealthy database connections and growing dead-letter queues.

Do not wait for customers to report production failures.

# **6. Day 5 — Customer acceptance and handover**

Day 5

This is the most important day of the entire six-week journey.

We invite the Transflower Retail Store owner for a final demonstration.

[Custom E-commerce Software That Scales With Your Business | iCoderz](https://images.openai.com/static-rsc-4/glWGWvED5gFuoTPwnEAWyF77unidg7f3Od5rxV9jSLFCnIxBB1gWASYeKWyWWyCBVgp71jlnJexNKw6jdZ1pzHP5UOAj1bM6BPaHDb5FBRIq-xW5bpT9i6Ol3xpaM4bQfYkqFYs4gfPK4zM4AITTGCc3YpTnUfKgca6jcNsWMGE?purpose=inline)

[icoderzsolutions.com](https://www.icoderzsolutions.com/custom-ecommerce-software.shtml?utm_source=chatgpt.com)

### **Customer acceptance scenario**

The store owner asks:

> "Show me how a customer can purchase a laptop from my store."

The student should demonstrate the following:

**Part A — Shopping experience**

1. Register a customer.
2. Log in.
3. Browse products.
4. Search for a laptop using natural language.
5. Compare products.
6. Add accessories to the shopping cart.

**Part B — Agentic shopping**

7. Ask the shopping assistant to prepare an order.
8. Show how specialist agents coordinate.
9. Display the order proposal.
10. Obtain explicit customer approval.

**Part C — Transaction processing**

11. Revalidate inventory and prices.
12. Place the order.
13. Verify order creation.
14. Demonstrate payment status.
15. Show the order in the admin dashboard.

**Part D — Production operations**

16. Demonstrate application health.
17. Show monitoring dashboard.
18. Demonstrate an application error and its logs.
19. Show how a background message is processed.
20. Explain backup and recovery procedures.

The objective is to demonstrate the complete business journey, not simply navigate through screens.

# **7. Customer handover documentation**

A professional engineer does not simply send the customer a Git repository and say, "Your application is ready."

We must prepare a proper handover package.

| Document              | Contents                                    |
| --------------------- | ------------------------------------------- |
| Business requirements | Customer needs and acceptance criteria      |
| HLD                   | High-level architecture                     |
| LLD                   | Classes, services, interfaces and workflows |
| ER diagram            | Database entities and relationships         |
| API documentation     | Endpoints and contracts                     |
| Deployment guide      | Infrastructure and deployment steps         |
| Configuration guide   | Environment variables and secret references |
| Testing report        | Unit, integration, E2E and AI evaluation    |
| Security report       | Access controls and security test results   |
| Operations guide      | Monitoring, alerts and incident procedures  |
| Backup guide          | Backup and restoration procedure            |
| Known limitations     | Deferred features and technical debt        |

### **Final project architecture documentation**

The team must produce these diagrams:

[Decoding E-Commerce Architecture: A Visual and Structural Guide](https://images.openai.com/static-rsc-4/ymFqgnCb6gJN8HBp5Zcom8SZeYgCh_ucVFkxc9DNcimsriCYI157JNKyiAx337F3GU5wtoogjOy2vB4i4umB7i1qDMQr3Pd3cxGTddR_MG5KL3ojysk8irauGgwjI3lEhfyEnoZsLd_YN581SPfxWO97xXs9kvBBth5YivwwrTo?purpose=inline)

**1. HLD diagram**

Application components and infrastructure

[Ecommerce Entity Relationship Diagram](https://images.openai.com/static-rsc-4/MDlVu1pe299WakkzdOl_9Q2dXyr3tKLTMAidItw3jKtX6NzptEQzaTEzX67_YnwKS2u_B19FF_zwr9SSoDlZrgl_GBYKI_gvXy1gWJFMlrKNM9aaSBptvsg2Gvf0YxBDSw--4P55piJiqSdZniG39r0kxfrwz6eOaiQ2N9_-Y1Y?purpose=inline)

**2. ER diagram**

Entities, keys and relationships

[Mermaid.js: Diagramming Made Simple | by krishankant singhal | Medium](https://images.openai.com/static-rsc-4/74QVvnKg6vqjEA9kRDZKFkd_4NK_jhiC_9exE9Fph6d2UldiOboHPG_dlmeBwRSoL2FS5gyXJhHy3bxhSFVvw80A4bMmYgB6wvy4iqA5SMCCZOWAF5r9FnjfI9-JKdX1X8e7mOXGSUt-kDpbE_74UfIaJw8j8lx5c7eC4qQLSds?purpose=inline)

**3. Sequence diagram**

Checkout and payment interactions

[Ship Like a Pro: Real CI/CD from Staging to Production | malkomich](https://images.openai.com/static-rsc-4/e6-KlfXWX10zp9RKWe6j4lf94I5Kq3Wxj5kHnZWyKLxxgC-1rt1AP7aOztmRCvqneWolNGSKBhwMoOwOThKYtHedi2-BA0CScsoZe6x2c6uH71Qh9qzTYHd1vcNSLPD8FJ18WmxULY2rtNUSN17ujLgHwTYfCQjzd3wJt0zwFjE?purpose=inline)

**4. Deployment diagram**

Cloud infrastructure and delivery pipeline

# **8. Six-week TAP project assessment**

Now let's evaluate the complete journey rather than just the final application.

| Assessment dimension                            | Weight   |
| ----------------------------------------------- | -------- |
| Business understanding and requirement analysis | 10%      |
| Domain modelling and architecture               | 10%      |
| Programming and commerce implementation         | 20%      |
| AI engineering and agent workflows              | 15%      |
| Testing and quality engineering                 | 15%      |
| Security and reliability                        | 10%      |
| Cloud deployment and DevOps                     | 10%      |
| Communication and customer demonstration        | 10%      |
| **Total**                                       | **100%** |

Every student must be able to explain the architecture, demonstrate an individual contribution and troubleshoot at least one failure scenario.

A working group project is not sufficient evidence of individual employability.

# **9. Final production acceptance checklist**

**Transflower Production Release Checklist**

0/12

Application is deployed over HTTPS

Customer registration and authentication work

Product catalogue and inventory are correct

Checkout and order processing are transactional

AI assistant uses actual business data

Agent workflows require appropriate approval

Unauthorized access tests pass

RabbitMQ processing and retries are verified

Monitoring and alerts are configured

Database backup and restoration are demonstrated

Customer acceptance scenarios pass

Handover documentation is complete

This checklist tracks your team's self-assessment. Production approval still requires actual evidence and customer acceptance.

# **10. The final TAP project demonstration**

The final presentation should be approximately 30 minutes.

| Time      | Presentation                             |
| --------- | ---------------------------------------- |
| 5 minutes | Business problem and customer journey    |
| 5 minutes | Application demonstration                |
| 5 minutes | Architecture and database                |
| 5 minutes | AI agents and workflows                  |
| 5 minutes | Testing, security and deployment         |
| 5 minutes | Customer questions and failure scenarios |

Ask each student to explain one engineering decision:

- Why did we choose a modular monolith?
- Why is MySQL the source of truth?
- Why is Redis not our permanent order database?
- Why do we need a transactional outbox?
- Why must the customer approve an order proposal?
- Why do we need both deterministic testing and AI evaluation?
- How do we recover when the LLM provider is unavailable?

These questions reveal whether students understand the solution or merely know how to operate the code.

# **11. What have we accomplished in six weeks?**

# **Transflower Retail Store**

Capstone project

[Retail Edit - Premium Launch – retainxcel](https://images.openai.com/static-rsc-4/AYxJmiPXm5s-emgcigYCpiv_yPyX9m2nyS1wYNx19ZFfNcbVs89NzZ7ykcM7mNpzX_vWUzyHQQDGZl2rQkWi_MV4dw6HhJDBEO_hyQ5NT3RXI1fyzDNO0xDqbYh7oAKc-a9q4PqKWylgoWLOLsbd-rPINvNL0239CfrTP1lD87s?purpose=inline)

[retainxcel.com](https://retainxcel.com/products/retail-edit-premium-launch?utm_source=chatgpt.com)

# **6**

Implementation weeks

# **1**

Integrated customer solution

# **4**

Engineering squads

# **1**

Customer handover

**Skills students have practised**

- Business discovery and requirement analysis.
- Object-oriented and domain modelling.
- ASP.NET Core and MySQL engineering.
- React and AI integration.
- Agentic workflows and messaging.
- Automated testing and security.
- Docker and Azure deployment.
- Customer communication and technical handover.

# **12. The Forward Deployed Engineer mindset**

Dear students,

Remember the journey we started six weeks ago.

The customer did not approach us asking for a C# class, a SQL query, a React component or an AI prompt.

The customer had a business problem.

We learned to understand that problem, design a solution, implement it, test it, deploy it and demonstrate its value.

That is the difference between learning a technology and becoming an engineer.

> A programmer asks: "What should I code?"
>
> A software engineer asks: "How should I design it?"
>
> A Forward Deployed Engineer asks: "What business problem are we solving, how will we deliver the solution, and how will we prove that it works?"

**Technology is a tool. Business value is the outcome. Engineering is the journey.**

# **What comes after Week 6?**

The first six weeks establish a complete solution delivery foundation. But the journey should not stop at deployment.

I recommend a second phase: **Week 7–12 — Production Product Engineering.**

## **Phase 2 — Scale, Improve and Operate**

1. **Week 7 — Real customer feedback**

   Observe actual customer behavior, collect feedback and prioritize improvements.
2. **Week 8 — Advanced data engineering**

   Sales analytics, reporting, business intelligence and data pipelines.
3. **Week 9 — Advanced AI engineering**

   Semantic retrieval, evaluation pipelines, model routing and AI cost optimization.
4. **Week 10 — Scalability**

   Caching strategy, load balancing, background workers, database optimization and scaling.
5. **Week 11 — Enterprise integration**

   External payment, shipping, CRM, ERP and notification integrations.
6. **Week 12 — Product evolution**

   Customer-driven roadmap, production incidents, release management and continuous improvement.

**My recommendation:** Make the deployed Transflower Retail Store the students' living engineering laboratory. Let them operate it, observe failures, respond to customer feedback and improve it continuously.

That is how a six-week project becomes a genuine learning experience in product engineering.