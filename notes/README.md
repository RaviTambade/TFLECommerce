# **The Forward Deployed Engineer Journey**

## **From Business Problem to a Live Online Shopping Application**

MISSION 01 · PRODUCT ENGINEERING · BUILD → DEPLOY → LEARN

Let's do something different.

I will not behave like a programming instructor who gives you code and explains syntax. I will act as your **Forward Deployed Engineer (FDE)**.

You will act as a developer working with me to understand a business, interact with its stakeholders, design a solution, build it, deploy it, and demonstrate it to a real customer.

Our mission:

**Build a simple online shopping solution and make it available on the internet.**

[Creá tu tienda online y página web en Argentina con IA, gestión empresarial y Wishopai Punto de Venta incluidos | Wishopai](https://images.openai.com/static-rsc-4/ZBhQJt2TWMVf5Y7C2v9HVt0_iQHSXSoiT54Cm3Oxw1QxIzJqYJ7pyg8kk_c8nisyszWZ-Z1xayAcD3aJwnGeLYJ7AJaU3W-xIMZegrpxYw-hP1GkAqydU2tmRmGPeiS1v683iMVgk3Epa7VEeaWDAHOb4mAXkXI4vvHo1Qs3oGE?purpose=inline)

[Checkout Payment Page :: Behance](https://images.openai.com/static-rsc-4/2rYV5c7ohVbPIOejdl1sGGQUg5JdaI7ykmKMnf6-ay4rqoPsjYMVQeLf1Mv-GbcCFW5n5IljmrJ_gndOasVGVA6liCE4IErxMVd_vJDc8DiC-11k_AEc1tbyHpY9JxrWTiIhyiZOOgWLTlMgV0Sd2fZiwq_CU4zqkJvw31n0Sws?purpose=inline)

[Order Management Dashboard by Sahariar Sajib on Dribbble](https://images.openai.com/static-rsc-4/cdjXNXXWbEF_8dKiuKcqwHg29_zjx0qoOSfg9F8y3LwDHJJPaXFJ9CU4_VyopSKD_iW5NhowCVFwAw1Q52eVRfHtci3wpnIjAefBox5gNVynth2osHeoM7vLhEcNvjR7Sz8uzDgIQbftClc-vT_7V0ICX90WjlFzuwWGbE6If5E?purpose=inline)

12

# **1. First, understand the FDE mindset**

Imagine a small retail business owner approaches us.

**Customer:** Ravi Sir, I have a retail shop. Customers visit my shop, select products, and pay at the counter. I want to start selling products online.

**Business Owner:** Can you build an online shopping application for me?

**Traditional Developer:** Sure. Tell me which technology you want. I can create Controllers, Services, Repositories and Database tables.

**Forward Deployed Engineer:** Wait! Before writing code, let me understand your business.

I will ask:

1. What products do you sell?
2. Who are your customers?
3. How do customers discover products?
4. How do customers place orders?
5. How do you manage inventory?
6. How do you receive payments?
7. How do you deliver products?
8. How do you manage cancellations and returns?

This is the first lesson:

> An FDE does not start with a technology problem. An FDE starts with a business problem.

# **2. Our business problem**

Let's define a fictional customer: Transflower Retail Store.

[Two businesswoman are managing, Female checking stock and update inventory information and another person check customer online order.](https://images.openai.com/static-rsc-4/-5IiFTKn2r_2FPNqD19XAa8c7G23RtI0XQfyIAtzSm7x2jAyMWJGUFC6qqZeWKiu3ElejUCYKY2gY0RdtbPV7PpErAZ7ClV7MoITixXZI3W-CO5oMsFXPP5rItqfi-g-6zXyA7dhjAldqt1x4nvakko6vGSkpCBPMZRT-XM2Ab2YYjUvAWyODBJmSqulQ9HC?purpose=inline)

The business owner wants to sell these products online:

- Laptops
- Mobiles
- Keyboards
- Headphones
- Computer accessories

Our first objective is not to build Amazon.

Our objective is to build a working Minimum Viable Product (MVP).

**Business outcome:** A customer should be able to discover a product, add it to a cart, place an order, and see the order confirmation.

# **3. Define the MVP**

Let's convert business requirements into application features.

**Customer application**

[Creá tu tienda online y página web en Argentina con IA, gestión empresarial y Wishopai Punto de Venta incluidos | Wishopai](https://images.openai.com/static-rsc-4/ZBhQJt2TWMVf5Y7C2v9HVt0_iQHSXSoiT54Cm3Oxw1QxIzJqYJ7pyg8kk_c8nisyszWZ-Z1xayAcD3aJwnGeLYJ7AJaU3W-xIMZegrpxYw-hP1GkAqydU2tmRmGPeiS1v683iMVgk3Epa7VEeaWDAHOb4mAXkXI4vvHo1Qs3oGE?purpose=inline)

**Product Catalog**

Browse products, search, view prices and descriptions.

[Cart Page designs, themes, templates and downloadable graphic elements on Dribbble](https://images.openai.com/static-rsc-4/Mx4hPsKWIKcdF0qjBTqwuwFkFR92rXX6CJhAqHFxkpS3k8zLENfy8tOQtpSqenowegbAUmo2KUDKKpfHjPdvjA7SIquHw9COixTErauslctqd2DyPpqcU7lJV4Qlwbx455NkJbgaijUuGxhr5miDiq5uk-3ayB8NkUTVRuD0Ius?purpose=inline)

**Shopping Cart**

Add products, remove products, update quantities.

[Multi-page vs One-page checkout. Pros and Cons](https://images.openai.com/static-rsc-4/xEEpMt47uDlupuUUDMotC4F622v4JrWontbYOhofD6invrjXuAPFOkv5qWG1icRACzPUMS4mwlNYZzuUtn_9OKBg5Ng9oBsLbZ6j4AGgvYbYJrVq_NFj8pOrlW5-RdqhbK7Uk2T6DX0GId18NkenA4ewpVOkLmxT5EDARgPqzdE?purpose=inline)

**Checkout**

Enter delivery details and confirm an order.

[Retino - Tracking](https://images.openai.com/static-rsc-4/abn_OFfBzmYxrvfDGKuwhqr3NZI-euz5GRbCbaq1FsCfsU3iL8Zgmas3kJ4dGY-nRCsghH0Exyb7vAUkDWXberJu0rUHp7my9U1ngI_ZhAkC9HLIxYYtCuWGLOjvF9P1f1JStlNwaQPV1lyDJlpK6STyRPxSNvg3PMQCKraREPE?purpose=inline)

**Order Management**

View order history and order status.

**Admin application**

- Add, update and delete products.
- Manage inventory.
- View customer orders.
- Update order status.

For the first release, we will use Cash on Delivery or simulated payment confirmation. We will integrate a real payment gateway later.

# **4. Design the architecture**

We will start with a modular monolithic application.

Why?

Because our objective is to deliver a working business solution, not to introduce unnecessary infrastructure.

[MediatR outside Vertical Slice Architecture, and why you are probably using it wrong | by Yuriy Ivon | Medium](https://images.openai.com/static-rsc-4/NzaKyduxDVvXtWC79Zic07fOAVP4HCMyqduH4Yr6NerMMqTvp2X-SLq4rNl6is3CUwdycX6Sxs8UwkKiNQRhY8G7zI2is-xu0FSaOnYY6yp7wueNZlde1cPkzV3Ov_BHJhIlfDon7wpD95Ibc9YsNYXu7ZwZsLNDom-TcGj9paw?purpose=inline)

[medium.com](https://medium.com/%40yurexus/mediatr-outside-vertical-slice-architecture-and-why-you-are-probably-using-it-wrong-3bfd45b0fe0e?utm_source=chatgpt.com)

Our technology stack:

| Layer           | Technology                       |
| --------------- | -------------------------------- |
| Frontend        | HTML, CSS, Bootstrap, JavaScript |
| Web application | ASP.NET Core MVC                 |
| Business logic  | C# Services                      |
| Data access     | Entity Framework Core            |
| Database        | MySQL 8                          |
| Authentication  | ASP.NET Core Identity            |
| Testing         | xUnit + Playwright               |
| Source control  | Git + GitHub                     |
| Deployment      | Docker + Cloud hosting           |

Our logical architecture:

```
       Customer / Admin
              |
              v
       ASP.NET Core MVC
              |
       -----------------
       |               |
       v               v
   Controllers     Authentication
       |
       v
     Services
       |
       v
    Repository
       |
       v
    EF Core ORM
       |
       v
      MySQL
```

Notice something important.

We are not creating microservices immediately.

First, we will understand the business workflow, build the complete application and establish a working deployment.

# **5. Our engineering roadmap**

We will execute this like a real product engineering team.

## **10 engineering milestones**

1. **Discovery and requirement engineering**

   Understand customer needs, business workflows, user stories and acceptance criteria.

   Business discovery
2. **Solution design**

   Create architecture, database schema, entity relationships, UI wireframes and API contracts.
3. **Development environment**

   Create Git repository, ASP.NET Core MVC project, MySQL database and development configuration.
4. **Product Catalog**

   Implement product CRUD, product listing, search and product details.
5. **Identity and Authentication**

   Implement registration, login, roles and authorization.
6. **Shopping Cart**

   Implement cart operations, quantity updates and price calculation.
7. **Order Processing**

   Implement checkout, order creation, inventory validation and order history.
8. **Testing and quality engineering**

   Unit testing, integration testing, UI automation, security checks and bug fixing.
9. **Containerization and deployment**

   Dockerize application, configure production database, secrets and hosting.
10. **Production readiness**

    Logging, monitoring, error handling, backups and customer demonstration.

# **6. Understand the business data model**

Before writing Controllers, let's think about the business entities.

[Lenda Dashboard - The Ultimate SQL Practice Platform](https://images.openai.com/static-rsc-4/FL6d7ttmzyHMbm5-tVzdoP9zf-Mi57UJpk1DyFrE-S2nqGGeWV4cFudUITCdeJFbvglckFYHcbIo0_dg00RclNvFRAwyDIVDPSFocp85lfbWBv0Cl4UFf-NJLfd28lq8_jxOWE-b2Np1lT-Cq4D4uMCVeFJsouJlpeMQ_WLt3k4?purpose=inline)

[top-sql.com](https://top-sql.com/?utm_source=chatgpt.com)

Our initial database model:

| Entity    | Responsibility            |
| --------- | ------------------------- |
| Customer  | Customer information      |
| Product   | Product details and price |
| Category  | Product classification    |
| Cart      | Customer shopping cart    |
| CartItem  | Products inside cart      |
| Order     | Customer purchase         |
| OrderItem | Products purchased        |
| Payment   | Payment information       |
| Address   | Delivery address          |

For example:

```
Customer
   |
   | places
   v
  Order
   |
   | contains
   v
 OrderItem
   |
   | references
   v
 Product
```

A business requirement becomes a domain model. A domain model becomes a database design. Database design influences our implementation.

That is engineering thinking.

# **7. Our first real-world sprint**

Let's simulate a customer requirement.

**Customer says:**

"I want my customers to see all available products when they open my shopping website."

As an FDE, I convert this into a user story.

**User Story:**

As a customer, I want to browse available products so that I can decide what I want to purchase.

**Acceptance criteria:**

1. Product listing should display product name.
2. Product listing should display price.
3. Product listing should display product image.
4. Out-of-stock products should be identified.
5. Clicking a product should open its details page.

Now we have a development task.

Our first implementation will look like this:

```
TransflowerShop/
│
├── Controllers/
│     ├── HomeController.cs
│     └── ProductsController.cs
│
├── Models/
│     ├── Product.cs
│     └── Category.cs
│
├── Services/
│     └── ProductService.cs
│
├── Repositories/
│     └── ProductRepository.cs
│
├── Data/
│     └── ShopDbContext.cs
│
├── Views/
│     ├── Home/
│     └── Products/
│
├── wwwroot/
│     ├── css/
│     ├── js/
│     └── images/
│
└── Program.cs
```

# **8. Production deployment is part of development**

A Forward Deployed Engineer does not stop when the application works on localhost.

Our final architecture will look something like this:

[🚀 Deploying a Full-Stack Application with Docker, Nginx, MySQL & Azure VM (Capstone Project Journey) | by Aarti Jadhav | Apr, 2026 | Medium](https://images.openai.com/static-rsc-4/0-kDewLMD-s6IVTv4FzymxslSgj9qMAx0G5wlAlMak1F1F1NriOBasitb-Lx0LI_O3-AMMlScxnMfWeyztbY3dQwhJGvIx5Uhaqny2-j51bu12zB2qh9JEyY6IKxR8mgahbI1hw6ujMX7yZ-2BF-7rcEwXwID9bNVD-6OeFFavs?purpose=inline)

[medium.com](https://medium.com/%40jadhavaarti056/deploying-a-full-stack-application-with-docker-nginx-mysql-azure-vm-capstone-project-678ab3467b2d?utm_source=chatgpt.com)

```
       Customer Browser
              |
              v
        HTTPS / Domain
              |
              v
        Cloud Hosting
              |
              v
       Docker Container
              |
              v
       ASP.NET Core MVC
              |
              v
        MySQL Database
```

We will eventually establish:

- Development environment
- Testing environment
- Production environment
- Git-based CI/CD pipeline
- Environment-specific configuration
- Database backup strategy
- Application logging and monitoring

Our final demonstration will be a publicly accessible shopping application.

# **9. Let's begin Mission 01**

I want you to work with me as an engineer, not just read the notes.

We will move one milestone at a time. I will give you the business challenge, you will make engineering decisions, and we will build the actual solution.

# **Mission 01 — Engineering setup**

Ready to start

**1. Which development stack shall we use?**

ASP.NET Core MVC + C#

Python + FastAPI

Node.js + React

**2. Which database?**

MySQL 8

SQL Server

PostgreSQL

**3. What is your current development comfort level?**

Beginner — guide me step by step

Intermediate — I can develop MVC applications

Advanced — focus on architecture and production engineering

**4. Where should we deploy?**

Microsoft Azure

AWS

Docker on a VPS

Local deployment first

Start Mission 01&#x20;

**One principle I want you to carry throughout this journey:**

> Don't measure your engineering success by how many lines of code you write. Measure it by how much business value your software delivers.

We will follow the complete journey:

**Understand → Design → Build → Test → Deploy → Observe → Improve.**

Let's build a real product, not just another classroom CRUD application.