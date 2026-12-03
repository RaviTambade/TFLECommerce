# **Week 1 — Build the Foundation Before Writing the Application**

**TAP Mission 18: Customer Discovery → Requirement Analysis → Domain Modelling → Solution Foundation**

Role: Forward Deployed Engineer | Project: Transflower Retail Store | Duration: 5 working days

Dear students,

Imagine the store owner tells you:

"I want an online shopping website. Customers should browse products, add items to a cart, make payments and track orders. Can you build it?"

A beginner immediately opens Visual Studio Code and starts creating controllers.

An experienced Forward Deployed Engineer asks:

"Before we build anything, can I understand how your business works?"

That is the difference between a programmer who receives instructions and an engineer who solves business problems.

[Structurer le management pour accompagner la croissance : enjeux RH et organisationnels en Région Sud](https://images.openai.com/static-rsc-4/dDcYNeq-dme1PTnPpwxe2oR2TQFug3fegfIXrYQfuqSV4NhEWEyxuPtbF5OUkuLjy--OF-bpl4y50UxzplvZDUT6rdFMQGJXdEBGgM862qLRu6U2rigQP0SkmHufUXNthdfPMfm56FCp5BSbqGnb1teRElaSZYHL9UnNy3klujA?purpose=inline)

[castel-hr-group.com](https://castel-hr-group.com/blog/structurer-management-croissance-entreprises-region-sud?utm_source=chatgpt.com)

## **1. Week 1 business objective**

By Friday, the student team should be able to demonstrate:

- A clear understanding of the retail business.
- Documented requirements and acceptance criteria.
- A basic domain model and database design.
- A reviewed application architecture.
- A running ASP.NET Core application connected to MySQL.
- A basic product catalogue API.

**Important:** No chatbot, agents or AI recommendations this week. First understand the business, its data and its rules. AI can assist implementation, but it cannot replace business understanding.

## **2. Day 1 — Conduct customer discovery**

Assign roles in the classroom:

- One student plays the store owner.
- One student acts as the Forward Deployed Engineer.
- One student acts as the business analyst.
- One student records requirements.
- One student observes and challenges assumptions.

### **Customer interview**

**Engineer:** How do customers currently purchase products?

**Store Owner:** They visit our shop, select products and pay at the counter.

**Engineer:** What problem are you trying to solve with an online store?

**Store Owner:** I want customers to browse products from home and place orders.

**Engineer:** Do you maintain product inventory?

**Store Owner:** Yes. We maintain stock in our existing system.

**Engineer:** What happens when two customers try to buy the last available laptop?

**Store Owner:** We should not sell the same laptop twice.

**Engineer:** Excellent. That is an important business rule. We need to protect inventory during checkout.

### **Questions students must ask**

| Area      | Discovery question                               |
| --------- | ------------------------------------------------ |
| Customers | Can customers browse without registering?        |
| Products  | Who adds and updates products?                   |
| Inventory | How is stock maintained?                         |
| Cart      | Should the cart survive logout?                  |
| Checkout  | What customer and delivery details are required? |
| Payment   | Which payment methods are supported?             |
| Orders    | Can customers cancel orders?                     |
| Admin     | Who manages products and orders?                 |
| Reports   | What information does the owner need?            |

**Mentor's lesson:** A requirement is not simply a feature request. It is an understanding of a business need, its constraints and its expected outcome.

## **3. Convert the conversation into requirements**

After the interview, the team prepares a requirements document.

### **Business problem statement**

Transflower Retail Store currently sells products through its physical shop. Customers cannot conveniently browse available products or place orders online. The owner needs a digital shopping platform that allows customers to discover products, place orders and track purchases while giving administrators control over products, stock and fulfilment.

### **User personas**

| Persona        | Goal                                             |
| -------------- | ------------------------------------------------ |
| Guest          | Browse and search products                       |
| Customer       | Register, manage cart, purchase and track orders |
| Administrator  | Manage products, inventory and orders            |
| Store operator | Process and fulfil orders                        |

### **Functional requirements**

| ID   | Requirement                                       |
| ---- | ------------------------------------------------- |
| FR01 | Customers can register and log in                 |
| FR02 | Visitors can browse active products               |
| FR03 | Customers can search and filter products          |
| FR04 | Customers can add products to a cart              |
| FR05 | Customers can update or remove cart items         |
| FR06 | Customers can place an order                      |
| FR07 | The system validates stock during checkout        |
| FR08 | Customers can view their order history            |
| FR09 | Administrators can manage products                |
| FR10 | Administrators can update order fulfilment status |

### **Non-functional requirements**

These requirements describe the quality of the solution.

- **Security:** Customers must only access their own carts and orders.
- **Performance:** Product browsing should remain responsive.
- **Reliability:** An order must not be created with invalid stock.
- **Maintainability:** Business modules should be independently understandable.
- **Scalability:** The application should support increasing customers and product volumes.
- **Observability:** Failures and important business operations should be traceable.

### **Write user stories with acceptance criteria**

Example:

**User story — Add product to cart**

As a customer, I want to add a product to my shopping cart so that I can purchase it later.

Acceptance criteria:

1. A customer can add an active product to the cart.
2. The requested quantity must be greater than zero.
3. The system must check available stock.
4. Adding an existing product should update its cart quantity rather than create duplicate cart lines.
5. The cart must belong to the authenticated customer.

A requirement becomes useful when the team can test whether it has been satisfied.

## **4. Day 2 — Domain modelling**

Now ask students:

"What are the important business objects in an online shopping system?"

They may answer:

- Customer
- Product
- Category
- ShoppingCart
- CartItem
- Order
- OrderItem
- Payment
- Address

These are not merely database tables. They represent concepts from the business domain.

### **First domain model**

## **Transflower Retail domain model**

**Customer**

CustomerId, Name, Email

**ShoppingCart**

CartId, CustomerId

**CartItem**

CartItemId, ProductId, Quantity

**Product**

ProductId, Name, Price, StockQuantity, CategoryId

**Order**

OrderId, CustomerId, OrderDate, Status, TotalAmount

**OrderItem**

OrderItemId, OrderId, ProductId, Quantity, UnitPrice

**Payment**

PaymentId, OrderId, Amount, Status, TransactionReference

Conceptual view for discussion. The final ER diagram should show primary keys, foreign keys, cardinality and constraints.

### **Mentor questions**

1. Why does an OrderItem store UnitPrice when Product already has Price?
2. What happens if an administrator changes the product price tomorrow?
3. Can one customer have multiple orders?
4. Can one order contain multiple products?
5. Should deleting a product delete historical order items?

Expected insight: OrderItem stores a price snapshot. Historical transactions must remain accurate even when the product catalogue changes.

### **Student task**

Draw a proper ER diagram showing:

- Primary keys and foreign keys.
- One-to-many relationships.
- Unique constraints.
- Required and optional relationships.
- Appropriate delete behaviors.

Do not design the database by blindly converting every noun into a table. Discuss the business meaning of each entity first.

## **5. Day 3 — Architecture and engineering decisions**

A customer expects a working solution, not a collection of disconnected technologies.

For the first release, choose a **modular monolith**.

Why?

Because the business is still small enough to operate as one deployable application. We can maintain clear module boundaries without introducing the operational complexity of multiple services.

## **Initial application architecture**

**Presentation Layer**

ASP.NET Core MVC / Web API

**Application Layer**

Use cases, services, validation

**Domain Layer**

Entities, business rules, interfaces

**Infrastructure Layer**

EF Core, MySQL, external integrations

**MySQL Database**

Persistent business data

### **Architecture decision record — ADR-001**

| Decision              | Reason                                  |
| --------------------- | --------------------------------------- |
| ASP.NET Core          | Application platform                    |
| MySQL                 | Relational business data                |
| EF Core               | Data access and migrations              |
| ASP.NET Core Identity | Authentication and user management      |
| Modular monolith      | Simpler deployment and clear boundaries |
| Docker                | Reproducible development and deployment |

Students must also write down alternatives they considered and why they rejected them.

For example, microservices are not rejected forever. They are deferred until independent scaling, deployment or team ownership provides a genuine reason.

## **6. Day 4 — Create the project foundation**

Now we have a business problem, requirements, domain model and architecture.

It's time to open the terminal.

### **Step 1: Create the solution**

```
mkdir TransflowerRetail
cd TransflowerRetail

dotnet new sln -n TransflowerRetail

dotnet new mvc -n TransflowerRetail.Web

dotnet sln add TransflowerRetail.Web/TransflowerRetail.Web.csproj

code .
```

### **Step 2: Create the project structure**

For this first iteration, keep the solution simple:

```
TransflowerRetail/
│
├── TransflowerRetail.sln
│
├── TransflowerRetail.Web/
│   ├── Controllers/
│   ├── Models/
│   ├── Views/
│   ├── wwwroot/
│   ├── Program.cs
│   └── appsettings.json
│
├── TransflowerRetail.Domain/
│   ├── Entities/
│   └── Interfaces/
│
├── TransflowerRetail.Application/
│   ├── DTOs/
│   └── Services/
│
├── TransflowerRetail.Infrastructure/
│   ├── Data/
│   └── Repositories/
│
└── tests/
```

Create the class libraries:

```
dotnet new classlib -n TransflowerRetail.Domain
dotnet new classlib -n TransflowerRetail.Application
dotnet new classlib -n TransflowerRetail.Infrastructure

dotnet sln add TransflowerRetail.Domain
dotnet sln add TransflowerRetail.Application
dotnet sln add TransflowerRetail.Infrastructure
```

Add project references:

```
dotnet add TransflowerRetail.Application reference TransflowerRetail.Domain

dotnet add TransflowerRetail.Infrastructure reference TransflowerRetail.Domain

dotnet add TransflowerRetail.Infrastructure reference TransflowerRetail.Application

dotnet add TransflowerRetail.Web reference TransflowerRetail.Application

dotnet add TransflowerRetail.Web reference TransflowerRetail.Infrastructure
```

### **Step 3: Configure MySQL**

Install compatible EF Core and Pomelo packages for the target .NET version.

```
dotnet add TransflowerRetail.Infrastructure package Microsoft.EntityFrameworkCore

dotnet add TransflowerRetail.Infrastructure package Pomelo.EntityFrameworkCore.MySql

dotnet add TransflowerRetail.Infrastructure package Microsoft.EntityFrameworkCore.Design
```

Create a development database:

```
CREATE DATABASE transflower_retail_db;
```

Configure the connection string using user secrets or environment variables rather than committing passwords.

Example development connection string:

```
{
  "ConnectionStrings": {
    "DefaultConnection": "server=localhost;database=transflower_retail_db;user=appuser;password=YOUR_LOCAL_PASSWORD"
  }
}
```

### **Step 4: Create the first domain entity**

In `TransflowerRetail.Domain/Entities/Product.cs`:

```
namespace TransflowerRetail.Domain.Entities;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public bool IsActive { get; set; } = true;

    public int CategoryId { get; set; }
}
```

In `Category.cs`:

```
namespace TransflowerRetail.Domain.Entities;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
```

**Mentor explanation:**

Why is Price a `decimal` and not a `double`?

Because financial values require predictable decimal arithmetic. Floating-point representation can introduce precision errors.

Why is `IsActive` present?

Because we may want to hide a product from the catalogue without deleting its historical references.

### **Step 5: Create the first database context**

In `TransflowerRetail.Infrastructure/Data/ShopDbContext.cs`:

```
using Microsoft.EntityFrameworkCore;
using TransflowerRetail.Domain.Entities;

namespace TransflowerRetail.Infrastructure.Data;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();
}
```

Register the context in the web application's dependency injection container:

```
using Microsoft.EntityFrameworkCore;
using TransflowerRetail.Infrastructure.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString =
    builder.Configuration.GetConnectionString("DefaultConnection");

builder.Services.AddDbContext<ShopDbContext>(options =>
{
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString));
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

The example starts with a plain `DbContext`. When we implement authentication, we will evolve it into an Identity-aware context.

### **Step 6: Create the first migration**

Install or use the EF Core CLI tool compatible with the project's EF Core version:

```
dotnet tool install --global dotnet-ef
```

Then:

```
dotnet ef migrations add InitialCatalog \
  --project TransflowerRetail.Infrastructure \
  --startup-project TransflowerRetail.Web
```

Apply it:

```
dotnet ef database update \
  --project TransflowerRetail.Infrastructure \
  --startup-project TransflowerRetail.Web
```

Run the application:

```
dotnet run --project TransflowerRetail.Web
```

Day 4 deliverable

A running ASP.NET Core application with a MySQL database and initial Product and Category tables.

## **7. Day 5 — Build and demonstrate the first catalogue API**

The first customer-visible capability is product discovery.

Create a simple ProductsController.

```
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using TransflowerRetail.Infrastructure.Data;

namespace TransflowerRetail.Web.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly ShopDbContext _context;

    public ProductsController(ShopDbContext context)
    {
        _context = context;
    }

    [HttpGet]
    public async Task<IActionResult> GetProducts()
    {
        var products = await _context.Products
            .Where(p => p.IsActive)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.StockQuantity
            })
            .ToListAsync();

        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetProduct(int id)
    {
        var product = await _context.Products
            .Where(p => p.Id == id && p.IsActive)
            .Select(p => new
            {
                p.Id,
                p.Name,
                p.Description,
                p.Price,
                p.StockQuantity
            })
            .FirstOrDefaultAsync();

        if (product is null)
            return NotFound();

        return Ok(product);
    }
}
```

For this first demonstration, direct EF Core access keeps the example small. In the next implementation step, move business logic into application services and return explicit DTO classes.

### **Insert sample products**

```
INSERT INTO Categories (Name)
VALUES
('Laptops'),
('Mobiles'),
('Accessories');

INSERT INTO Products
(Name, Description, Price, StockQuantity, IsActive, CategoryId)
VALUES
('Dell Inspiron', 'Laptop for developers', 65000, 10, 1, 1),
('HP Pavilion', 'Laptop for students', 58000, 8, 1, 1),
('Wireless Mouse', 'Bluetooth mouse', 1200, 25, 1, 3);
```

Test the endpoint:

```
GET https://localhost:<port>/api/products
```

Expected response:

```
[
  {
    "id": 1,
    "name": "Dell Inspiron",
    "description": "Laptop for developers",
    "price": 65000,
    "stockQuantity": 10
  }
]
```

The port will be the HTTPS port assigned when your application starts.

## **8. Friday — Customer demonstration**

The student team presents its work to the mentor, who plays the role of the store owner.

[2025年度　秋季インターンシップ・成果発表会｜ニュース｜株式会社シーエスイー - あなたのITを支えるソリューションパートナー](https://images.openai.com/static-rsc-4/MFmWqhw38UER6CIitc2Rh3asFGqVyeqoYnGFvMN1P3K03PWyCs2EPTvTdQpE-fFma6U5s7rKS0jHGGgm8BXMqKyJ9bJREwgYIc7a-JtcxbVH9myHd8WZizRO3Z_DfCtcgM69FXMoW-QIQVKPoNWmONHKOmJtz_rlGdCfzypMgbA?purpose=inline)

[cseinfo.co.jp](https://www.cseinfo.co.jp/news/181.html?utm_source=chatgpt.com)

The mentor asks:

1. Can I see all active products?
2. Can I retrieve one product by ID?
3. What happens if I request a product that doesn't exist?
4. What happens if the database is unavailable?
5. Where are the product records stored?
6. Why did you choose a modular monolith?
7. Why do you store OrderItem.UnitPrice separately from Product.Price?
8. What happens if the store owner deactivates a product?

Students must answer using their actual implementation and design decisions—not memorized definitions.

## **9. Week 1 assessment**

| Assessment area                      | Marks   |
| ------------------------------------ | ------- |
| Customer discovery and communication | 15      |
| Requirements and acceptance criteria | 15      |
| Domain modelling and ER design       | 20      |
| Architecture decisions               | 15      |
| ASP.NET Core implementation          | 20      |
| MySQL integration and testing        | 10      |
| Demonstration and explanation        | 5       |
| **Total**                            | **100** |

**Week 1 Definition of Done**

0 of 10 completed

0%

Customer interview documented

Business problem statement prepared

Functional and non-functional requirements written

User stories and acceptance criteria reviewed

Domain model and ER diagram completed

Architecture decision recorded

ASP.NET Core solution created

MySQL connected successfully

Product catalogue API demonstrated

Basic failure cases tested

## **10. Mentor's final message**

Dear students,

This week we did not build a complete shopping application.

We built something more important: a shared understanding of the business.

Remember:

- Requirements explain what the customer needs.
- Domain modelling explains the business concepts.
- Architecture explains how we organize the solution.
- Code implements the design.
- Testing provides evidence that the implementation works.

An AI coding assistant can generate a controller in seconds. But it cannot take responsibility for whether that controller implements the right business rule.

**AI can accelerate implementation. Engineering judgment determines whether we are building the right solution.**

**Next mission — Week 2: Build the Commerce Engine.**

We will implement the Product Catalogue properly, then introduce Identity, Shopping Cart, Inventory validation, Checkout and Order Processing. The students will move from a running prototype to a real transactional shopping application.