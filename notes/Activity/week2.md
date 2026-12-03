# **TAP FDE Journey — Week 2**

# **Mission 20: Build the Commerce Engine**



Implementation week

Real-world application engineering



**Theme: From a running prototype to a transactional shopping application.**

Dear students,

Last week, we visited the customer, understood the retail business, identified problems, defined the MVP and designed our initial solution architecture.

Now the customer is waiting.

The store owner asks:

> "You understood my business. When can my customers actually start purchasing products from my online store?"

This is where engineering begins.

We are going to build the Commerce Engine of Transflower Retail Store.

## **1. What are we building this week?**

[Vender en Bol.com: descubre nuestra guía completa](https://images.openai.com/static-rsc-4/TTBIQT6BRjsTB_nfvaLDWtur_JNeoBNjqO3njLyusSAhsJhqx7UARITlyPy3KD88ur19eEg-D1C0bj1KTWus2i57nXC3Fys1xBHHLPIzWipvSv9EyQGiWzatVir8nBpQz9SLG7oPIbpbTEtqQs4H8Kk8L4Ni6ey9Iq55Z3syEXs?purpose=inline)

[Indian Payment Gateway for International Merchants - Paytm](https://images.openai.com/static-rsc-4/Gh6IxwrM3qChioIi5aufE30m2Q0gbJPvIq0XsRrrQQGItaSGLpGJd2CjfCoFiO-sePXCazHxigy39h7CCtj4iq1wZO9xG-Fit58kv1qQWvPHT3Kc0Pqbm6R4g4LxZHP9YygVcZorqTWDOK_iti7xQss_zXnUHKZ7tI2ihYLNPQ0?purpose=inline)

[Order Management Dashboard by Sahariar Sajib on Dribbble](https://images.openai.com/static-rsc-4/cdjXNXXWbEF_8dKiuKcqwHg29_zjx0qoOSfg9F8y3LwDHJJPaXFJ9CU4_VyopSKD_iW5NhowCVFwAw1Q52eVRfHtci3wpnIjAefBox5gNVynth2osHeoM7vLhEcNvjR7Sz8uzDgIQbftClc-vT_7V0ICX90WjlFzuwWGbE6If5E?purpose=inline)

10

By Friday, our application should support this complete customer journey:

## **Customer shopping journey**

1. **Register / Login**

   Customer creates an account and authenticates.
2. **Browse Catalogue**

   Customer searches products and views details.
3. **Add to Cart**

   Customer selects products and quantities.
4. **Validate Inventory**

   Application checks product availability.
5. **Checkout**

   Customer confirms shipping details and purchase.
6. **Create Order**

   Application creates an order with item and price snapshots.
7. **View Order History**

   Customer can see their previous orders.

Our objective is not merely to make these screens work. We must ensure that the underlying business transactions are correct.

## **2. Week 2 architecture**

We will continue with the modular monolith architecture.

**ASP.NET Core MVC / Web API**

Controllers, Razor Views, HTTP endpoints

**Application Layer**

Services, DTOs, validation, use cases

**Identity**

**Catalog**

**Inventory**

**Shopping Cart**

**Orders**

**Payments**

**Infrastructure**

EF Core, MySQL, transactions, external integrations

**Technology stack**

| Component      | Technology              |
| -------------- | ----------------------- |
| Backend        | ASP.NET Core 10 / C#    |
| Database       | MySQL 8                 |
| ORM            | Entity Framework Core   |
| Authentication | ASP.NET Core Identity   |
| Frontend       | MVC Razor + Bootstrap   |
| Testing        | xUnit + Playwright      |
| Development    | VS Code / Visual Studio |
| Deployment     | Docker                  |

Use compatible versions of EF Core and the Pomelo MySQL provider for the target framework.

# **3. Five-day implementation plan**

**Monday — Product Catalogue**

Day 1

[E-Commerce Website, Electronics & Accessories by Rubel Ahmed on Dribbble](https://images.openai.com/static-rsc-4/EjYNdFMKi945guve3rYFSyKjmk5MIRFDNszqMHCI2KVzMd7Uh8Bj05izDzpi1f8jHFZQzgR8LBQPAv3M1HaVv9Mnj1AP9Y0yjUadDbNH5lisv0f_RkpxjynCXODg4GKxGPblnyq4V1WgCcxDezlH01fa2vhFjhnUlNXSd-vzJv0?purpose=inline)

[dribbble.com](https://dribbble.com/shots/26110280-E-Commerce-Website-Electronics-Accessories?utm_source=chatgpt.com)

**Business requirement:** Customers should discover and explore products.

Implementation:

- Product and Category entities.
- Product database and EF Core configuration.
- Product listing and details.
- Search, filtering and pagination.
- Admin product creation and updates.

Deliverable: A working product catalogue connected to MySQL.

**Tuesday — Identity and Authentication**

Day 2

[Creating a Modern Sliding Login and Sign-Up Form with HTML, CSS, and JavaScript | by Parthasarathi A S | Medium](https://images.openai.com/static-rsc-4/cS9yvFe5HSuWlRHI0DK1SdExxTcIoIEQjHZtW70gCBa58xQ_FYP1TTVJhWDeCZJ5Qi5ZH831VAfKq0Tv_x21B1ozat9hPo34EUpKhOPhDSyxSvnTb4psdGhwLH1j8N5QzYXBEwzK0d4GxydTq8f58zn6DFxnJHXrgrzbJzSb7a8?purpose=inline)

[medium.com](https://medium.com/%40csksarathi07/creating-a-modern-sliding-login-and-sign-up-form-with-html-css-and-javascript-4f8244d3c5f3?utm_source=chatgpt.com)

**Business requirement:** Every customer must have a secure account.

Implementation:

- ApplicationUser.
- ASP.NET Core Identity.
- Registration and login.
- Password hashing and cookie authentication.
- Customer and Admin roles.
- Authorization using `[Authorize]`.

Deliverable: Customers can register, log in and access protected pages.

**Wednesday — Shopping Cart and Inventory**

Day 3

[E-Commerce (Orders) Inspirations for Web UI](https://images.openai.com/static-rsc-4/hp7SPi8RPKjPoAgj7WZ9d9GYZWsaBSTNqbr4HMlOgQYi5OmAxoU934QoqJmJ13q0N6TbxaEKEbLwe7_3mDaoGJGtAEuwVxwPJBKhtWq3uroMdA1jf99gxEPpjOiI3blMc3PZBUPFGIC93Rx6alSpOeAFQcxmz23nqFoh5_v6Pr8?purpose=inline)

[shuffle.dev](https://shuffle.dev/inspirations/e-commerce-orders?utm_source=chatgpt.com)

**Business requirement:** Customers should select products without exceeding available stock.

Implementation:

- ShoppingCart and CartItem.
- Add, remove and update quantity.
- Customer-specific carts.
- Inventory availability checks.
- Product price display.
- Database constraints and validation.

Deliverable: A working cart with stock validation.

**Thursday — Checkout and Order Processing**

Day 4

[Order Details designs, themes, templates and downloadable graphic elements on Dribbble](https://images.openai.com/static-rsc-4/9uhuV9LZM1f54A9RH-oBVmh-X3rfpieyOUBTIllRnDL43W6nan-VUs8HNpU7rF3kyJmCjFDMdgQyUfKBm2bqxsnXMa16VsXcbqJp8r34BsGX6EfE-yPZIN4H0pr2RM3VSlJDfJPcFTVWYmtWmcnt7RjoaB_GL768vB-k8dlxaxk?purpose=inline)

[dribbble.com](https://dribbble.com/tags/order-details?utm_source=chatgpt.com)

**Business requirement:** Convert a customer's cart into a valid order.

Implementation:

- Checkout form and shipping address.
- Order and OrderItem entities.
- Product and price revalidation.
- Database transaction.
- Atomic stock decrement.
- Cart clearing after successful order creation.

Deliverable: A customer can place a valid order.

**Friday — Integration and Customer Demo**

Day 5

[UOKiK wytropi manipulacje w sieci. Sztuczna inteligencja sprawdzi każdy twój koszyk](https://images.openai.com/static-rsc-4/oUSKR66XN0gg8vboQxKVZ40m5KpTwuO6Ii2dJUQuP-kpd31MBdIxqN3xKLbgD-CyHQow8SOx-IFC8QsSS7UPo1EeIpcxE7LI4iNAh5ddwquJiM2R_A-G9NjbQyHP_l2cnsjBBIEOwVpzyntUjK5P7NmhIJdxOX03Kl_PIc0mpbk?purpose=inline)

[wiadomoscihandlowe.pl](https://www.wiadomoscihandlowe.pl/e-commerce-i-e-grocery/uokik-walczy-z-dark-patterns-przy-pomocy-ai-2533232?utm_source=chatgpt.com)

**Business requirement:** Demonstrate the complete shopping journey.

Implementation:

- Customer order history.
- Admin order listing.
- Integration testing.
- Playwright end-to-end testing.
- Error handling and validation.
- Customer acceptance demo.

Deliverable: A working commerce engine.

# **4. Day 1 — Build the Product Catalogue properly**

Let's begin with the foundation.

A retail store sells products. Products belong to categories. A product has a price, stock quantity, description and availability status.

Our first job is to translate this business language into domain objects.

### **Step 1: Create the solution**

```
mkdir TransflowerShop
cd TransflowerShop

dotnet new sln -n TransflowerShop

dotnet new mvc -n TransflowerShop

dotnet sln add TransflowerShop/TransflowerShop.csproj

code .
```

### **Step 2: Organize the project**

For this initial learning implementation, we will use folders within the MVC project. As the application grows, we can extract separate class libraries.

```
TransflowerShop/
│
├── Controllers/
│   ├── HomeController.cs
│   └── ProductsController.cs
│
├── Models/
│   ├── Product.cs
│   └── Category.cs
│
├── Data/
│   └── ShopDbContext.cs
│
├── Services/
│   └── ProductService.cs
│
├── ViewModels/
│   └── ProductViewModel.cs
│
├── Views/
│   ├── Products/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   └── Shared/
│
├── wwwroot/
├── appsettings.json
└── Program.cs
```

### **Step 3: Design the Product entity**

```
namespace TransflowerShop.Models;

public class Product
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public string Description { get; set; } = string.Empty;

    public decimal Price { get; set; }

    public int StockQuantity { get; set; }

    public string? ImageUrl { get; set; }

    public int CategoryId { get; set; }

    public Category? Category { get; set; }

    public bool IsActive { get; set; } = true;
}
```

### **Step 4: Design the Category entity**

```
namespace TransflowerShop.Models;

public class Category
{
    public int Id { get; set; }

    public string Name { get; set; } = string.Empty;

    public ICollection<Product> Products { get; set; }
        = new List<Product>();
}
```

Mentor explanation:

- Product has a relationship with Category.
- One category can contain multiple products.
- A product belongs to one category.
- `CategoryId` represents the foreign key.
- `Category` is the navigation property.

### **Step 5: Create the database context**

```
using Microsoft.EntityFrameworkCore;
using TransflowerShop.Models;

namespace TransflowerShop.Data;

public class ShopDbContext : DbContext
{
    public ShopDbContext(DbContextOptions<ShopDbContext> options)
        : base(options)
    {
    }

    public DbSet<Product> Products => Set<Product>();

    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Product>()
            .Property(p => p.Price)
            .HasPrecision(12, 2);

        modelBuilder.Entity<Product>()
            .HasOne(p => p.Category)
            .WithMany(c => c.Products)
            .HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Product>()
            .HasIndex(p => p.Name);
    }
}
```

### **Step 6: Configure MySQL**

Install the packages:

```
dotnet add package Pomelo.EntityFrameworkCore.MySql

dotnet add package Microsoft.EntityFrameworkCore.Design
```

In `appsettings.Development.json`:

```
{
  "ConnectionStrings": {
    "ShopDb": "server=localhost;database=transflower_shop;user=shopuser;password=local_dev_password"
  }
}
```

Use a local development credential only; do not commit production credentials.

In `Program.cs`:

```
using Microsoft.EntityFrameworkCore;
using TransflowerShop.Data;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();

var connectionString =
    builder.Configuration.GetConnectionString("ShopDb");

builder.Services.AddDbContext<ShopDbContext>(options =>
    options.UseMySql(
        connectionString,
        ServerVersion.AutoDetect(connectionString)
    )
);

var app = builder.Build();

app.UseHttpsRedirection();
app.UseStaticFiles();

app.UseRouting();

app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.Run();
```

### **Step 7: Create the database migration**

```
dotnet ef migrations add InitialCatalog

dotnet ef database update

dotnet run
```

The application now has a database-backed product catalogue foundation.

# **5. Important engineering decisions**

Before students move to Identity and the Shopping Cart, they must understand these principles.

| Concern            | Engineering rule                                      |
| ------------------ | ----------------------------------------------------- |
| Product price      | Use `decimal`, not `double`                           |
| Inventory          | Never allow negative stock                            |
| Product visibility | Inactive products must not appear in public catalogue |
| Product identity   | Use stable primary keys                               |
| Category           | Enforce foreign key relationship                      |
| Search             | Validate and limit user input                         |
| Pagination         | Avoid loading the entire catalogue                    |
| Database           | Use migrations and constraints                        |

One important design decision: the Product entity is not the same thing as a Product ViewModel or API DTO. The database model should not automatically become the public HTTP contract.

# **6. Commerce engine — critical transaction design**

Thursday is the most important engineering day of this week.

Imagine two customers trying to purchase the last laptop.

**Initial inventory: 1 laptop**

**Customer A**

Requests 1 laptop.

**Customer B**

Requests 1 laptop.

**Inventory validation**

Order accepted

Out of stock

Exactly one purchase succeeds. The database must enforce this under concurrent requests.

A naive implementation:

```
if (product.StockQuantity > 0)
{
    product.StockQuantity--;

    await db.SaveChangesAsync();
}
```

can fail under concurrency because two requests may read the same stock value before either saves.

A safer approach is a conditional atomic update:

```
var affectedRows = await db.Products
    .Where(p => p.Id == productId &&
                p.IsActive &&
                p.StockQuantity >= quantity)
    .ExecuteUpdateAsync(setters => setters
        .SetProperty(
            p => p.StockQuantity,
            p => p.StockQuantity - quantity
        ));

if (affectedRows == 0)
{
    throw new InvalidOperationException(
        "Product unavailable or insufficient stock."
    );
}
```

This is one building block of checkout. The stock update, order creation, order items and cart clearing must all be handled within a database transaction. Revalidate the price from the database, and save order-item snapshots rather than relying on future product values.

For production, also consider idempotency keys, transaction isolation, cancellation, and handling ambiguous client retries.

# **7. Friday customer acceptance test**

Students must demonstrate this scenario without mentor assistance:

1. Register a customer.
2. Log in.
3. Browse the catalogue.
4. Search for a laptop.
5. Open product details.
6. Add the laptop to the cart.
7. Change quantity.
8. Checkout.
9. Confirm order creation.
10. Verify that inventory has decreased.
11. View order history.
12. Log in as admin and verify the order.

Negative test cases:

- Customer tries to add an inactive product.
- Customer requests more than available stock.
- Customer tries to access another customer's order.
- Customer submits an invalid quantity.
- Two customers attempt to buy the last item.
- Checkout fails halfway through and leaves no partial order.

## **8. Week 2 assessment**

| Skill                      | Weight |
| -------------------------- | ------ |
| Product domain modelling   | 15%    |
| EF Core and MySQL          | 15%    |
| Identity and authorization | 15%    |
| Cart and inventory logic   | 20%    |
| Checkout and transactions  | 20%    |
| Testing and demonstration  | 15%    |

**Definition of Done — Week 2**

Students must have:

- Working product catalogue.
- Secure customer registration and login.
- Customer-specific shopping cart.
- Inventory validation.
- Transactional checkout.
- Order history and admin order view.
- Automated tests for important business rules.
- Successful end-to-end customer demonstration.

## **9. The FDE lesson of Week 2**

Dear students,

A shopping cart is not just a page displaying products.

Checkout is not just a button.

An order is not just a database record.

These are business operations that involve money, inventory, customer trust and consistency.

A professional engineer must understand what happens when two customers purchase the same product, when the database fails halfway through checkout, or when the customer clicks the purchase button twice.

**That is the difference between writing code and engineering a commerce solution.**

### **Next mission — Week 3: AI-Enabled Commerce**

We will introduce AI into the working commerce engine:

- Natural-language product search.
- Product recommendation engine.
- AI shopping assistant.
- RAG-based customer support.
- Secure tool calling with ASP.NET Core.
- AI evaluation using real shopping scenarios.

The principle remains unchanged:

**First build a correct commerce engine. Then introduce intelligence into it.**