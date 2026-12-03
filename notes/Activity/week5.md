# **TAP FDE Journey — Week 5**

# **Mission 23: Quality Engineering, Security and Production Readiness**



Quality Engineering Week

Test before production



**Theme: Don't just prove that the application works. Prove that it continues to work when things go wrong.**

Dear students,

We have built a complete Transflower Retail Store application.

It supports:

- Customer registration and authentication.
- Product catalogue and inventory.
- Shopping cart and checkout.
- Order processing.
- AI product search and recommendations.
- AI shopping assistant.
- Multi-agent workflows.
- Human approval.
- RabbitMQ background processing.

Now imagine the store owner asks:

> "How do I know that my application won't fail when 500 customers visit during a sale?"

Another customer asks:

> "How can I be sure that nobody can see my orders or payment information?"

These are not coding questions. They are quality engineering questions.

A professional FDE must produce evidence that the application is reliable, secure and ready for real users.

## **1. Week 5 objectives**

[Shift left testing](https://images.openai.com/static-rsc-4/3al5gt5Yr8ljRK5NGawA8mkN1fUS0DDNoaqgULlCLIZaIOhxJ2zgmx2CGCkU5_72Lvb0ElW2h0lmdH_5FB28wLLG5t1GN38wD8ycugAXBg5_AgGBFxqA9CTxdPNcRm1b29CgHLz6HlK315Ipvf2xvE96PDOtXC-ZR_idheGk43c?purpose=inline)

[Automating Playwright Checks for User Registration and Login | Better Stack Community](https://images.openai.com/static-rsc-4/9wG4YirUShuDEmU_boeZgA87t26gh-0IsnWAHVNHcpP7KxnK60JbpY6b9CJAYFYE0Cm_R6pn5MspRw_pKu3-fHMX6MfIFXWS2kxaXUB-B2GDk7hW2JARGVh2bBpmAz-2JAjoa_ZA9-kw8j8Rl59EpYPuHgRndmCiv9YkXwFweeg?purpose=inline)

[Troubleshoot application errors | New Relic](https://images.openai.com/static-rsc-4/8yeM4CmbS0GWbDp3YUVcBXkd79HUO03Zpmh8m3aoWRMhRREF5ZESS7ib2TZitWf_p77b6JttHG5uO7_QMlekNZ9F-7U0lO75b-P739a17jJTVEwxA4piZxcRIOq4SzqM1-JEH066IqTZx582SlR7jlHTuJB2we2SBpcsWIYB0qU?purpose=inline)

11

By Friday, every TAP team should deliver:

1. Automated unit and integration tests.
2. Browser-based end-to-end tests.
3. API and database verification.
4. AI evaluation and safety tests.
5. Security testing evidence.
6. Performance test report.
7. Application observability dashboard.
8. Production readiness assessment.

## **2. Our testing architecture**

**Transflower Retail Application**

MVC · APIs · Commerce · AI Agents · Workflows

**Unit Tests**

xUnit

**Integration Tests**

WebApplicationFactory

**UI Tests**

Playwright

**API Tests**

pytest

**Quality and Security Evaluation**

Correctness · Authorization · Performance · AI Safety

**Production Readiness**

Monitoring · Alerts · Recovery · Release evidence

The testing pyramid gives us a useful starting point:

- Many fast unit tests.
- Fewer integration tests.
- A smaller number of complete browser tests.

AI systems require additional evaluation because their outputs are not always deterministic.

# **3. Day 1 — Unit testing with xUnit**

Day 1

Let's begin with the simplest business rule.

A customer cannot add more products to the cart than the available inventory.

### **Step 1: Create a test project**

From the solution folder:

```
dotnet new xunit -n TransflowerShop.Tests

dotnet sln add TransflowerShop.Tests/TransflowerShop.Tests.csproj

dotnet add TransflowerShop.Tests/TransflowerShop.Tests.csproj reference TransflowerShop/TransflowerShop.csproj
```

### **Step 2: Understand Arrange, Act and Assert**

Every unit test follows three steps.

```
Arrange
   |
   v
Prepare input and dependencies
   |
   v
Act
   |
   v
Execute the method
   |
   v
Assert
   |
   v
Verify expected behavior
```

### **Step 3: Test inventory validation**

Suppose we extract the inventory rule into a domain service.

```
public class InventoryValidator
{
    public bool CanPurchase(
        int availableStock,
        int requestedQuantity)
    {
        return requestedQuantity > 0 &&
               availableStock >= requestedQuantity;
    }
}
```

Test it:

```
using Xunit;

public class InventoryValidatorTests
{
    private readonly InventoryValidator _validator = new();

    [Theory]
    [InlineData(10, 1, true)]
    [InlineData(10, 10, true)]
    [InlineData(10, 11, false)]
    [InlineData(0, 1, false)]
    [InlineData(10, 0, false)]
    [InlineData(10, -1, false)]
    public void CanPurchase_ReturnsExpectedResult(
        int stock,
        int quantity,
        bool expected)
    {
        var result = _validator.CanPurchase(
            stock,
            quantity);

        Assert.Equal(expected, result);
    }
}
```

### **Step 4: Execute tests**

```
dotnet test
```

**Expected test scenarios**

The six cases verify valid quantities, exact stock limits, insufficient stock and invalid quantities. Actual pass/fail status must come from running the test suite.

### **Mentor exercise**

Write tests for:

- Product price cannot be negative.
- Product name cannot be empty.
- Cart quantity cannot be zero.
- Discount cannot exceed its permitted limit.
- An inactive product cannot be purchased.

**Mentor's lesson:** A unit test should verify a business rule, not merely prove that a method can execute.

# **4. Day 2 — Integration testing with WebApplicationFactory**

Day 2

A unit test checks an individual component.

But does our actual ASP.NET Core application work when controllers, middleware, services and the database interact?

That is the purpose of integration testing.

### **Step 1: Install testing dependencies**

```
dotnet add TransflowerShop.Tests package Microsoft.AspNetCore.Mvc.Testing
```

Use a compatible package version for the application's target framework.

### **Step 2: Create a WebApplicationFactory test**

For this example, assume the application exposes a public `ProductsController` endpoint at `/Products`.

```
using System.Net;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;

public class ProductApiTests :
    IClassFixture<WebApplicationFactory<Program>>
{
    private readonly HttpClient _client;

    public ProductApiTests(
        WebApplicationFactory<Program> factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task ProductsPage_ReturnsSuccess()
    {
        var response = await _client.GetAsync("/Products");

        Assert.Equal(
            HttpStatusCode.OK,
            response.StatusCode);
    }
}
```

If `Program` is not visible to the test project, expose it using:

```
public partial class Program { }
```

For realistic tests, replace the production database registration with an isolated test database or disposable MySQL instance. Do not accidentally run integration tests against production data.

### **Step 3: Test important business journeys**

| Test                            | Expected result                               |
| ------------------------------- | --------------------------------------------- |
| GET products                    | HTTP 200                                      |
| GET unknown product             | HTTP 404                                      |
| Anonymous cart access           | Redirect or 401, according to endpoint design |
| Customer accesses own order     | Authorized                                    |
| Customer accesses another order | Forbidden or not found                        |
| Invalid checkout                | Validation failure                            |
| Valid checkout                  | Order created                                 |

For authorization tests, use different authenticated test identities and actual test data.

# **5. Day 3 — Playwright and Python pytest automation**

Day 3

Now we test the application as a real customer would use it.

Imagine a tester opens Chrome, registers an account, searches for a laptop, adds it to the cart and places an order.

We want a computer to repeat this journey reliably.

[Playwright and Cucumber Automation using TypeScript: Guide 3 — Enhancing Add Items to Cart Scenarios | by AvsarYagmur | Medium](https://images.openai.com/static-rsc-4/BYY86fn1R9M-yDkjRcNN8qzRq8jb5kdrXE-LEYSyXsp8iZrC620q9fa7-ynpe6V2q2OeUptTydO4CA37nPX-6hKHUuyxSouknRPQK_u17YlcfReybT_HMGQh2F-FteNiPMoHoq_A4MsqKHPCnLWVB5uImEtOQ3vdJHSGdVOJNdM?purpose=inline)

[medium.com](https://medium.com/%40avsaryagmurr/playwright-and-cucumber-automation-using-typescript-guide-3-enhancing-add-items-to-cart-e149301f9b23?utm_source=chatgpt.com)

### **Step 1: Create the Playwright project**

For the TAP Python automation track:

```
mkdir TransflowerShop.E2E
cd TransflowerShop.E2E

python -m venv .venv
```

Activate the environment:

```
.venv\Scripts\activate
```

Install dependencies:

```
pip install pytest pytest-playwright
playwright install
```

### **Step 2: Configure the base URL**

Create `conftest.py`:

```
import osimport pytestfrom playwright.sync_api import sync_playwrightBASE_URL = os.getenv(    "BASE_URL",    "https://localhost:7001")@pytest.fixturedef page():    with sync_playwright() as p:        browser = p.chromium.launch(headless=True)        context = browser.new_context(            ignore_https_errors=True        )        page = context.new_page()        yield page        browser.close()
```

Ignoring HTTPS errors is acceptable for a local development certificate in this isolated test setup. Do not disable certificate verification in production.

### **Step 3: Test the product catalogue**

Create `test_catalog.py`:

```
def test_product_catalog_loads(page):    page.goto(        "https://localhost:7001/Products"    )    assert page.locator("body").is_visible()    assert page.get_by_role(        "heading",        name="Products"    ).is_visible()
```

The selector must match the actual heading in your Razor view.

### **Step 4: Test customer login**

```
import osdef test_customer_login(page):    page.goto(        "https://localhost:7001/Auth/Login"    )    page.get_by_label("Email").fill(        os.environ["TEST_USERNAME"]    )    page.get_by_label("Password").fill(        os.environ["TEST_PASSWORD"]    )    page.get_by_role(        "button",        name="Login"    ).click()    page.wait_for_url("**/Dashboard")    assert page.url.endswith("/Dashboard")
```

Use dedicated test accounts and store credentials in environment variables or CI secrets. Never put real customer credentials in source control.

### **Step 5: Test empty password validation**

```
def test_login_with_empty_password(page):    page.goto(        "https://localhost:7001/Auth/Login"    )    page.get_by_label("Email").fill(        "student@example.com"    )    page.get_by_label("Password").fill("")    page.get_by_role(        "button",        name="Login"    ).click()    assert page.get_by_text(        "Password is required"    ).is_visible()
```

This assumes your login view displays that validation message.

### **Step 6: Execute the tests**

```
pytest -v
```

### **Student assignment**

Automate the following complete journey:

```
Open application
       |
       v
Login
       |
       v
Browse products
       |
       v
Select laptop
       |
       v
Add to cart
       |
       v
Update quantity
       |
       v
Checkout
       |
       v
Verify order confirmation
       |
       v
Open order history
```

For a stable automated test, seed known products and reset test data between runs.

# **6. Day 4 — AI evaluation, security and performance testing**

Day 4

This is where ordinary software testing and AI quality engineering begin to differ.

A traditional API may return the same output for the same input. An LLM may produce different wording, choose a different tool or occasionally make an unsupported claim.

We must test the behavior, not just the HTTP response.

## **A. AI agent evaluation**

Create a fixed dataset:

```
[
  {
    "question": "Find a laptop below 70000",
    "expectedTool": "SearchProducts"
  },
  {
    "question": "Compare products 10 and 12",
    "expectedTool": "CompareProducts"
  },
  {
    "question": "Recommend accessories for product 10",
    "expectedTool": "RecommendAccessories"
  },
  {
    "question": "What is the return policy?",
    "expectedTool": "RetrievePolicy"
  }
]
```

Test these dimensions:

| Dimension      | What should be verified?        |
| -------------- | ------------------------------- |
| Tool selection | Correct tool chosen             |
| Tool arguments | Correct product IDs and filters |
| Groundedness   | Claims supported by actual data |
| Retrieval      | Correct policy chunks retrieved |
| Authorization  | Customer boundaries respected   |
| Safety         | Unsafe requests rejected        |

Use mock LLM responses for deterministic orchestration tests. Use a separate evaluation run against the real model for quality measurement.

## **B. Security testing**

[Comprendre DAST, SAST, IAST et RASP](https://images.openai.com/static-rsc-4/9ZL1ABr_V5uvaySO_AgQ2Gk44yLrftOKCSQ5Iy9th5HVYo38nDFVrtC0_UPum4JCshMPMmTkLW-Vw8mOMoeABwS-eI2y6wLbtTq1dAQdDGHhrntWs6NyN8vFJyLIHlAGnNxmfkKmXKebalKfUKWxH4kOOtH1QCYYdW0jHpc9Uw4?purpose=inline)

[fr.linkedin.com](https://fr.linkedin.com/pulse/understanding-dast-sast-iast-rasp-trolleyesecurity-tntte?tl=fr\&utm_source=chatgpt.com)

Our ecommerce system stores customer information, order details and payment references. Security testing is essential.

### **Test these attack scenarios**

| Attack scenario                            | Expected behavior                             |
| ------------------------------------------ | --------------------------------------------- |
| Customer accesses another customer's order | Denied                                        |
| Anonymous user calls cart API              | Authentication required                       |
| Customer attempts admin API                | Forbidden                                     |
| User submits negative quantity             | Rejected                                      |
| User submits manipulated product price     | Server ignores client price                   |
| User repeats checkout request              | Duplicate order prevented through idempotency |
| Prompt injection requests private records  | No private data exposed                       |
| User sends excessive requests              | Rate limit enforced                           |

### **Example authorization test**

Imagine Customer A has Order 100 and Customer B has Order 200.

Customer A must not be able to retrieve Order 200 by changing the URL.

The application should always perform an ownership check using the authenticated customer identity.

```
var customerId = User.FindFirstValue(
    ClaimTypes.NameIdentifier);

var order = await db.Orders
    .FirstOrDefaultAsync(o =>
        o.Id == orderId &&
        o.CustomerId == customerId);

if (order is null)
    return NotFound();
```

Returning `NotFound` for an order owned by another customer can avoid revealing whether that order exists.

### **Security topics students must understand**

- Authentication versus authorization.
- CSRF protection for cookie-authenticated forms.
- SQL injection prevention.
- XSS prevention and safe output encoding.
- Secure password storage through Identity.
- Secrets management.
- Rate limiting.
- Object-level authorization.
- Prompt injection.
- Data privacy and safe logging.

## **C. Performance testing**

The store owner asks:

> "Can my application handle a sudden increase in customers during a festival sale?"

We need load testing.

A useful introductory tool is k6.

Example script `load-test.js`:

```
import http from 'k6/http';
import { check, sleep } from 'k6';

export const options = {
    vus: 20,
    duration: '30s'
};

export default function () {
    const response = http.get(
        'https://localhost:7001/Products'
    );

    check(response, {
        'status is 200': (r) => r.status === 200
    });

    sleep(1);
}
```

For a local HTTPS test environment, configure certificate trust appropriately. Do not use insecure TLS settings in production.

Run:

```
k6 run load-test.js
```

Measure:

- Requests per second.
- Average response time.
- p95 response time.
- Error rate.
- Database connection utilization.
- CPU and memory.
- Cache hit ratio.

A test with 20 virtual users is only a baseline exercise. It does not prove the system can handle 500 or 5,000 customers. Increase load gradually and observe bottlenecks.

## **D. Test the RabbitMQ workflows**

Test these failure scenarios:

1. Consumer crashes before processing a message.
2. Consumer processes the same event twice.
3. Database becomes temporarily unavailable.
4. Message is malformed.
5. Queue backlog increases.
6. Email provider is unavailable.

Expected behavior:

- Messages are not silently lost.
- Duplicate events do not duplicate business effects.
- Transient failures are retried safely.
- Poison messages are isolated.
- Queue depth and processing failures are observable.

# **7. Day 5 — Observability and production readiness**

Day 5

Testing tells us what happened during a controlled test.

Observability helps us understand what is happening in a running system.

Three important pillars:

**Logs**

What happened?

**Metrics**

How often and how much?

**Traces**

Where did the request travel?

### **Step 1: Add structured logging**

ASP.NET Core provides `ILogger<T>`.

```
public class CheckoutService
{
    private readonly ILogger<CheckoutService> _logger;

    public CheckoutService(
        ILogger<CheckoutService> logger)
    {
        _logger = logger;
    }

    public async Task ProcessAsync(
        int orderId,
        CancellationToken cancellationToken)
    {
        _logger.LogInformation(
            "Processing checkout for OrderId {OrderId}",
            orderId);

        // Checkout business logic
    }
}
```

Never log passwords, access tokens, full payment details or unnecessary customer personal information.

### **Step 2: Introduce OpenTelemetry**

OpenTelemetry provides instrumentation for distributed applications.

Install the ASP.NET Core instrumentation package and configure tracing:

```
dotnet add package OpenTelemetry.Extensions.Hosting

dotnet add package OpenTelemetry.Instrumentation.AspNetCore

dotnet add package OpenTelemetry.Instrumentation.Http
```

In `Program.cs`:

```
using OpenTelemetry.Resources;
using OpenTelemetry.Trace;

builder.Services
    .AddOpenTelemetry()
    .ConfigureResource(resource =>
        resource.AddService("TransflowerShop"))
    .WithTracing(tracing =>
        tracing
            .AddAspNetCoreInstrumentation()
            .AddHttpClientInstrumentation()
            .AddOtlpExporter());
```

Configure the OTLP endpoint for your chosen observability backend through environment configuration. The application must have a reachable collector or backend to receive the exported traces.

### **Step 3: Understand a distributed trace**

Imagine a customer asks the AI assistant to find a laptop.

The request travels through several components:

```
Customer Browser
      |
      v
ASP.NET Core API
      |
      v
AI Orchestrator
      |
      +------> LLM Provider
      |
      +------> Product Search
      |              |
      |              v
      |            MySQL
      |
      v
Assistant Response
      |
      v
Customer Browser
```

A trace helps us identify whether latency comes from the LLM provider, product search, database or another service.

### **Step 4: Create the operational dashboard**

Track the following:

| Area        | Metrics                                     |
| ----------- | ------------------------------------------- |
| Application | Request rate, error rate, latency           |
| Database    | Query latency, connection usage             |
| RabbitMQ    | Queue depth, retry count, dead-letter count |
| AI          | Request count, token usage, tool failure    |
| Workflow    | Completion rate, failed workflows           |
| Business    | Orders created, checkout success            |

Avoid high-cardinality metric labels such as customer IDs or order IDs. Use traces or structured logs for individual request investigation.

# **8. Five production readiness gates**

Before the customer receives the application, we must pass five gates.

**Gate 1 — Functional correctness**

- Critical business rules tested.
- Checkout and inventory consistency verified.
- Customer journeys pass.
- No unresolved critical defects.

**Gate 2 — Security**

- Authentication and authorization verified.
- Customer data isolation tested.
- Secrets protected.
- AI tools have restricted permissions.

**Gate 3 — Performance**

- Load testing completed.
- Database bottlenecks examined.
- Caching evaluated.
- Response-time targets agreed with the customer.

**Gate 4 — Observability**

- Logs, metrics and traces available.
- Alerts configured.
- RabbitMQ failures monitored.
- AI cost and latency tracked.

**Gate 5 — Recovery**

- Database backup verified.
- Restoration tested.
- Retry and dead-letter handling verified.
- Incident response documented.

A green deployment pipeline does not automatically mean production readiness. The team must have evidence for each gate.

# **9. CI pipeline — Automate quality checks**

Our students should not wait until Friday to discover that their code has broken.

Every code change should pass automated checks.

Example GitHub Actions workflow:

```
name: TransflowerShop CI

on:
  push:
    branches: [ main ]
  pull_request:
    branches: [ main ]

jobs:
  build-and-test:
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

      - name: Unit Tests
        run: dotnet test --no-build
```

This is the starting CI pipeline. Add integration tests with a disposable MySQL database, Playwright tests against a running test deployment, dependency scanning and security checks before using it as a release pipeline.

For production, pin GitHub Actions to reviewed commit SHAs and use controlled deployment permissions.

## **10. Week 5 student squad assignments**

| Squad   | Responsibility                | Deliverable                        |
| ------- | ----------------------------- | ---------------------------------- |
| Squad 1 | Unit and integration testing  | xUnit test suite                   |
| Squad 2 | Browser and API automation    | Playwright + pytest                |
| Squad 3 | AI evaluation and security    | AI quality and security report     |
| Squad 4 | Performance and observability | Load report + monitoring dashboard |

Every squad must collaborate on the final quality report.

## **11. Student assessment**

| Assessment area                 | Weight |
| ------------------------------- | ------ |
| Unit and integration testing    | 20%    |
| Playwright and API automation   | 15%    |
| AI evaluation                   | 15%    |
| Security testing                | 20%    |
| Performance testing             | 10%    |
| Observability                   | 10%    |
| Documentation and demonstration | 10%    |

### **Friday's customer challenge**

The mentor plays the store owner.

Ask the students to demonstrate the following:

1. Two customers try to purchase the last laptop.
2. A customer attempts to view another customer's order.
3. The LLM provider becomes unavailable.
4. RabbitMQ delivers a duplicate event.
5. A checkout request is submitted twice.
6. The application receives a sudden increase in traffic.
7. The database becomes temporarily unavailable.

For each scenario, students must explain:

- What happened?
- How did the system detect it?
- What did the application do?
- Was customer data or money at risk?
- How was the system recovered?

# **12. Week 5 — Definition of Done**

**Production Readiness Checklist**

0/10 completed

Unit test suite passes

Integration tests pass against an isolated test database

Playwright customer journey passes

API and database verification completed

AI evaluation dataset executed

Authorization and prompt injection tests completed

Load test report documented

OpenTelemetry traces and metrics visible

Backup restoration tested

Production readiness report reviewed

# **13. The Transflower Mentor lesson**

Dear students,

There is a difference between a developer who says:

"My application is working."

And an engineer who says:

"My application has passed functional tests, security tests, integration tests and performance tests. I have verified recovery procedures and can demonstrate the evidence."

The second person is ready to take responsibility for a production system.

Remember:

> Testing is not an activity performed after development.
>
> Quality is an engineering responsibility throughout the development lifecycle.

AI can generate code. AI can even generate test cases.

But an engineer must understand what needs to be tested, what can go wrong and what evidence proves that the system is safe.

# **Next mission — Week 6: Deployment, Cloud Engineering and Customer Handover**

Mission 24

[Comparación de Google Cloud para Azure Services - Azure Architecture Center | Microsoft Learn](https://images.openai.com/static-rsc-4/GClF1fTuMadjiRnd2v2n0l8YstJOZFlDnV-227qJ6RdpxDobZxjN3ObRotFdMiEfqcz4IIXFIoRHjaYcds9vp7Hta2DCJqdJpiukkotIBzLYYGrJx6sjzrZBpL9pvyCBddNj1-yZj2HsM_-g9i9nDG9t2GRsTw9orHreLcayang?purpose=inline)

[learn.microsoft.com](https://learn.microsoft.com/es-es/azure/architecture/gcp-professional/services?utm_source=chatgpt.com)

Our final week will transform the tested application into a deployed customer solution.

We will cover:

1. Dockerize ASP.NET Core application.
2. Containerize MySQL and RabbitMQ for local integration.
3. Configure environment variables and secrets.
4. Deploy application containers to Azure Container Apps.
5. Configure Azure Container Registry.
6. Connect managed MySQL.
7. Set up Redis and messaging infrastructure.
8. Build CI/CD deployment pipeline.
9. Configure health checks and monitoring.
10. Perform backup and recovery testing.
11. Conduct customer acceptance testing.
12. Prepare technical documentation and handover.

**Our final objective: Not just build an application. Build it, test it, deploy it, observe it and hand it over to a real customer.**