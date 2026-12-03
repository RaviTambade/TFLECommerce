# **TAP FDE Journey — Week 4**

# **Mission 22: Agentic Commerce and Workflow Engineering**



Agent Engineering Week

From AI Assistant to AI Agents



**Theme: Build an intelligent shopping experience that can plan, coordinate tools, execute workflows and request human approval.**

Dear students,

Last week, we built an AI shopping assistant.

A customer could ask for a laptop, compare products, receive recommendations and ask questions about store policies.

Now imagine the store owner gives us a bigger requirement:

> "I don't want customers to perform every shopping step manually. I want an intelligent assistant that understands their requirements, researches products, compares alternatives, recommends accessories and prepares an order for approval."

This is a different level of engineering.

We are moving from conversational AI to agentic workflows.

## **1. Understand the difference**

Consider three generations of shopping applications.

**Generation 1 — Traditional Shopping Application**

[commercetools | Drupal.org](https://images.openai.com/static-rsc-4/QV5exOT8SlrEDs9WqLM0PE4ZLy_Q73Zsm2UrlEH3JGcWBga7RWKptciRrvoSeWEidBU2zd44N6ziCDkuo_YJfEhfGiDf12DLH8X_htwybCSrMg9Vzsyo3nYD85-2UUphqdj9zKXNsotBOGPwRwaorrdGicjMy-Nw-F6ugv3iKd4?purpose=inline)

[drupal.org](https://www.drupal.org/project/commercetools?utm_source=chatgpt.com)

Customer searches, selects, adds to cart and checks out manually.

**Generation 2 — AI Shopping Assistant**

[AI Chatbot for Ecommerce | Recover 25% of Abandoned Carts](https://images.openai.com/static-rsc-4/5zofv1CLybrdDijZTOT6h_0rmtLS-NULn7FyjjeqWUUIRsvm2ujV7BMwR9tlhP3cBS4JqVkClPe36N0Se7dvIqab_JHRmyFXqRBSCJ6MVaYDb1Yd2IXYqqZ-2bm_Oqbi0mXYbT7y7NpZ89MPhTWERHntKlFd14mRKnaMR4D4RNU?purpose=inline)

[bitontree.com](https://www.bitontree.com/ai-chatbot-for-ecommerce?utm_source=chatgpt.com)

Customer communicates in natural language. AI searches products and explains options.

**Generation 3 — Agentic Shopping Application**

[12-Month Roadmap to Agentic Ecommerce | Alhena AI](https://images.openai.com/static-rsc-4/woSVGNSX0jY0k4EzArWCZZaVTIR1TsHfN-KI2l7v0wMvIkLxJd_hiIx1HaoSSi6mW4av5Xn4Obo-DKdaYYcaSZe7mNm-yhbQE8BQuckn0AcPyR9RWVtcX4dObCDGgzWhAKuXjNvLwxISlqFEo5exJ_52hOLKussAuaOo4d34T6c?purpose=inline)

[alhena.ai](https://alhena.ai/blog/agentic-ecommerce-roadmap-12-months/?utm_source=chatgpt.com)

Customer describes an objective. Agents coordinate multiple tasks and prepare an actionable workflow.

The important difference:

| Traditional application | AI assistant            | Agentic workflow                         |
| ----------------------- | ----------------------- | ---------------------------------------- |
| User controls each step | AI helps with decisions | AI coordinates a sequence                |
| Fixed interaction       | Conversational          | Goal-oriented                            |
| Business logic in code  | Tools plus LLM          | Tools, state, orchestration and policies |
| Usually short-lived     | Conversation-oriented   | Can persist across sessions              |

An agent is not simply an LLM with a fancy name. It is a controlled system that uses reasoning, tools, context and application-enforced permissions to make progress toward a goal.

# **2. Our Week 4 business scenario**

A customer visits Transflower Retail Store and says:

> "I need a laptop for software development. My budget is ₹70,000. Compare the best options, recommend accessories, prepare my order and let me review it before purchasing."

Our system must complete this journey:

## **Agentic shopping workflow**

1. **Understand customer requirements**

   Extract budget, purpose and specifications.
2. **Product Expert Agent**

   Searches the real product catalogue.
3. **Shopping Advisor Agent**

   Compares alternatives and recommends products.
4. **Order Intelligence Agent**

   Prepares an order proposal and checks business constraints.
5. **Retail Coordinator**

   Coordinates agents and validates the complete proposal.
6. **Human approval**

   Customer reviews products, quantities, prices and delivery details.
7. **Commerce application**

   Revalidates and places the order after explicit approval.

Notice that the agent prepares the order, but the customer authorizes the purchase.

We are not allowing an LLM to independently charge a payment method or place an order.

# **3. Day 1 — Design the multi-agent architecture**

Day 1

First, identify the responsibilities of each agent.

**Retail Coordinator Agent**

Understands the goal and coordinates specialists

**Product Expert**

Catalogue search and product facts

**Shopping Advisor**

Comparisons and recommendations

**Customer Support**

Policies and customer questions

**Order Intelligence**

Order proposal and order status

**ASP.NET Core Commerce Services**

Authorization · Inventory · Orders · Payments

### **Agent responsibilities**

| Agent              | Allowed responsibility                                       |
| ------------------ | ------------------------------------------------------------ |
| Product Expert     | Search and retrieve product details                          |
| Shopping Advisor   | Compare and recommend                                        |
| Customer Support   | Retrieve policy information                                  |
| Order Intelligence | Prepare order proposals and retrieve authorized order status |
| Retail Coordinator | Plan and coordinate tasks                                    |

The coordinator should not have unrestricted database access. It delegates work to approved agents.

### **Step 1: Define a common agent contract**

Create a new folder named `Agents`.

```
public record AgentTask(
    string TaskId,
    string CustomerId,
    string Instruction,
    string? Context
);

public record AgentResult(
    string AgentName,
    bool Success,
    string Summary,
    string? DataJson,
    string? Error
);

public interface IAgent
{
    string Name { get; }

    Task<AgentResult> ExecuteAsync(
        AgentTask task,
        CancellationToken cancellationToken);
}
```

Why create a common interface?

Because the coordinator should communicate with agents through a consistent contract rather than depend on every agent's internal implementation.

### **Step 2: Implement Product Expert Agent**

```
public class ProductExpertAgent : IAgent
{
    private readonly IShoppingAssistantTools _tools;

    public string Name => "ProductExpert";

    public ProductExpertAgent(
        IShoppingAssistantTools tools)
    {
        _tools = tools;
    }

    public async Task<AgentResult> ExecuteAsync(
        AgentTask task,
        CancellationToken cancellationToken)
    {
        var request = new ProductSearchRequest
        {
            MaxPrice = 70000,
            PageNumber = 1,
            PageSize = 10
        };

        var products = await _tools.SearchProductsAsync(
            request,
            cancellationToken);

        return new AgentResult(
            Name,
            true,
            $"Found {products.Count} matching products.",
            System.Text.Json.JsonSerializer.Serialize(products),
            null
        );
    }
}
```

This is an introductory implementation. In the complete version, the coordinator passes a validated requirement object rather than hardcoding the budget.

### **Step 3: Register the agent**

```
builder.Services.AddScoped<IAgent, ProductExpertAgent>();
```

As the number of agents increases, use keyed registrations or an explicit agent registry to resolve approved agents by name.

**Mentor question:** Why shouldn't every agent implement its own database access?

Because shared application services enforce business rules, and agents should have narrowly scoped capabilities. We want to avoid duplicating authorization, inventory and pricing logic.

# **4. Day 2 — Build the Retail Coordinator**

Day 2

The coordinator is responsible for translating a business goal into a controlled execution plan.

Consider this input:

```
Find a laptop under ₹70,000.
Compare three options.
Recommend accessories.
Prepare an order proposal.
```

The coordinator can create a plan:

```
{
  "tasks": [
    {
      "agent": "ProductExpert",
      "instruction": "Find laptops under 70000"
    },
    {
      "agent": "ShoppingAdvisor",
      "instruction": "Compare the available laptops"
    },
    {
      "agent": "ShoppingAdvisor",
      "instruction": "Recommend compatible accessories"
    },
    {
      "agent": "OrderIntelligence",
      "instruction": "Prepare an order proposal"
    }
  ]
}
```

The model may propose this plan, but our application must validate every agent name, task count, arguments and permission before execution.

### **Step 1: Create an agent registry**

```
public interface IAgentRegistry
{
    IAgent? GetAgent(string name);
}
```

A simple implementation:

```
public class AgentRegistry : IAgentRegistry
{
    private readonly IReadOnlyDictionary<string, IAgent> _agents;

    public AgentRegistry(IEnumerable<IAgent> agents)
    {
        _agents = agents.ToDictionary(
            a => a.Name,
            StringComparer.OrdinalIgnoreCase);
    }

    public IAgent? GetAgent(string name)
    {
        return _agents.TryGetValue(name, out var agent)
            ? agent
            : null;
    }
}
```

Register it:

```
builder.Services.AddScoped<IAgentRegistry, AgentRegistry>();
```

### **Step 2: Execute a controlled plan**

```
public class RetailCoordinator
{
    private readonly IAgentRegistry _registry;

    public RetailCoordinator(IAgentRegistry registry)
    {
        _registry = registry;
    }

    public async Task<List<AgentResult>> ExecuteAsync(
        List<AgentTask> tasks,
        CancellationToken cancellationToken)
    {
        if (tasks.Count == 0 || tasks.Count > 5)
            throw new InvalidOperationException(
                "Invalid agent plan.");

        var results = new List<AgentResult>();

        foreach (var task in tasks)
        {
            var agent = _registry.GetAgent(task.Instruction);

            if (agent is null)
                throw new InvalidOperationException(
                    "Agent is not allowed.");

            var result = await agent.ExecuteAsync(
                task,
                cancellationToken);

            results.Add(result);

            if (!result.Success)
                break;
        }

        return results;
    }
}
```

For this illustrative skeleton, the task needs an explicit `AgentName` property. The production contract should separate the agent identifier from the task instruction:

```
public record AgentTask(
    string TaskId,
    string AgentName,
    string CustomerId,
    string Instruction,
    string? Context
);
```

Then resolve the agent using `task.AgentName`.

Also, do not use sequential execution for independent work unnecessarily. Product search and policy retrieval may run concurrently, while comparison must wait for search results.

### **Execution patterns**

| Pattern      | Example                                       |
| ------------ | --------------------------------------------- |
| Sequential   | Search products → Compare products            |
| Parallel     | Search products + Retrieve warranty policy    |
| Hierarchical | Coordinator → Specialist agents → Coordinator |

**Engineering lesson:** Multi-agent architecture is about task coordination and boundaries, not simply running several LLMs simultaneously.

# **5. Day 3 — Durable shopping workflows**

Day 3

Now the customer closes the browser after asking the assistant to prepare an order.

What happens to the workflow?

A normal in-memory object disappears when the application restarts.

We need durable workflow state.

### **Conversation versus workflow**

| Conversation                           | Workflow                        |
| -------------------------------------- | ------------------------------- |
| Stores user and assistant messages     | Stores business execution state |
| Supports dialogue                      | Supports task progression       |
| May contain contextual history         | Must survive process restarts   |
| Not sufficient to authorize a purchase | Tracks approval and execution   |

### **Step 1: Define workflow states**

```
public enum ShoppingWorkflowStatus
{
    Started,
    RequirementsCaptured,
    ProductsSelected,
    ProposalPrepared,
    AwaitingApproval,
    Approved,
    Processing,
    Completed,
    Failed,
    Cancelled,
    Expired
}
```

### **Step 2: Create workflow state**

```
public class ShoppingWorkflow
{
    public Guid Id { get; set; }

    public string CustomerId { get; set; }
        = string.Empty;

    public ShoppingWorkflowStatus Status { get; set; }

    public string RequirementJson { get; set; }
        = string.Empty;

    public string? SelectedProductsJson { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime UpdatedAtUtc { get; set; }
}
```

Persist it in MySQL.

Do not depend on Redis or a browser session for durable business workflow state.

### **Step 3: Create the workflow service**

```
public interface IShoppingWorkflowService
{
    Task<Guid> StartAsync(
        string customerId,
        string requirementJson,
        CancellationToken cancellationToken);

    Task<ShoppingWorkflow?> GetAsync(
        Guid workflowId,
        string customerId,
        CancellationToken cancellationToken);
}
```

The `customerId` must come from the authenticated principal, not from an untrusted request body.

### **Step 4: Control state transitions**

An AI model must never directly assign arbitrary workflow statuses.

The workflow service should enforce transitions such as:

```
Started
   |
   v
RequirementsCaptured
   |
   v
ProductsSelected
   |
   v
ProposalPrepared
   |
   v
AwaitingApproval
   |
   v
Approved
   |
   v
Processing
   |
   v
Completed
```

A failed workflow may enter a recovery or cancellation path, depending on the stage.

Use a version column or optimistic concurrency token to prevent two requests from approving or modifying the same workflow simultaneously.

# **6. Day 4 — Human approval and order execution**

Day 4

This is the most important business-control boundary.

The assistant says:

> "I found a suitable laptop and two accessories. Would you like me to prepare this order?"

Before the customer approves, display the exact proposal.

## **Order proposal — Example**

[Laptop Hangzhou - High Quality Gaming & Office Laptops](https://images.openai.com/static-rsc-4/EO_MOFDdvEhcknQYBB3OOhjUKOM0PXux7nqB5abDIt-dQB0qbzcgXykfuZwe9knzRXWPphj1pOa14wLr_9z44ApkU5TD57nW98H-xGfVKc2chsuzGTwiBknhIC4hbQ6v1zYtZ13JpmCVPtXyJyXIJLbVejuMGibwh6sWmbm-BTo?purpose=inline)

**Developer Laptop**

Quantity: 1

**₹65,000**

[DELUX | GAMING DEVICE | ERGONOMIC MOUSE AND KEYBOARD | OFFICE DEVICE](https://images.openai.com/static-rsc-4/SOFlaM6leHRKOgf9ff36vWVxDZJB9H-gRYIZZ5fSElu0bm_aWCHUiU62FttpZIo_W34K4sje75SHJM9-FeIugo9n14wVyRsF7zFR86FGta9cjDTjicl03Id7taA4G0D2Alo2rDmdrZ4OX2255laY4If7OUx_z-k4RySdwEvnwr8?purpose=inline)

**Wireless Mouse**

Quantity: 1

**₹1,200**

[Case Logic Propel | Case Logic | United States](https://images.openai.com/static-rsc-4/cpferTm7yBYp0SSwX_xVc4Q2Iy4DdwJkqHhVQJ-qUJX2xbtvW-T0Zn0r1eQKMYcYlqSk0UKNgr98PouvcN6fI8D5MtzVi6KGcwCqIf0-uLsRs4tmlAO7xA2OrFuvV3mGiE2bZ6isgm5GyCMAW7p5v1tuZArXXMzPT3cei7kLp_Y?purpose=inline)

**Laptop Backpack**

Quantity: 1

**₹1,800**

**Total proposal**

# **₹68,000**

Illustrative prices, not live catalogue data. Shipping and taxes must be shown separately when applicable.

The customer must be able to inspect the exact products, quantities, prices, shipping address, delivery charges, taxes and final amount.

### **Step 1: Define approval data**

```
public enum ApprovalStatus
{
    Pending,
    Approved,
    Rejected,
    Expired
}

public class WorkflowApproval
{
    public Guid Id { get; set; }

    public Guid WorkflowId { get; set; }

    public string CustomerId { get; set; }
        = string.Empty;

    public ApprovalStatus Status { get; set; }

    public string OrderSnapshotJson { get; set; }
        = string.Empty;

    public DateTime CreatedAtUtc { get; set; }

    public DateTime ExpiresAtUtc { get; set; }

    public DateTime? RespondedAtUtc { get; set; }
}
```

### **Step 2: Approval API**

```
[Authorize]
[HttpPost("{workflowId:guid}/approve")]
public async Task<IActionResult> Approve(
    Guid workflowId,
    CancellationToken cancellationToken)
{
    var customerId = User.FindFirstValue(
        ClaimTypes.NameIdentifier);

    if (string.IsNullOrEmpty(customerId))
        return Unauthorized();

    var result = await workflowService.ApproveAsync(
        workflowId,
        customerId,
        cancellationToken);

    return Ok(result);
}
```

The workflow service must verify:

- Workflow belongs to the authenticated customer.
- Workflow is awaiting approval.
- Approval has not expired.
- Approval has not already been consumed.
- The exact approved snapshot still matches the order being processed.

If price, quantity, availability or delivery terms have changed, request approval again.

### **Step 3: What happens after approval?**

```
Customer approves
       |
       v
Application validates approval
       |
       v
Revalidates product prices
       |
       v
Revalidates inventory
       |
       v
Creates order in MySQL transaction
       |
       v
Records order items
       |
       v
Consumes approval
       |
       v
Publishes OrderPlaced event
       |
       v
Payment / fulfilment workflow
```

Use the transactional outbox pattern when publishing the order event. This ensures the order and its event record are committed together.

For payments, use an authorized payment flow and provider confirmation. Do not treat the customer's workflow approval as proof of successful payment.

# **7. Day 5 — RabbitMQ, reliability and failure recovery**

Day 5

Some activities should not block the customer's checkout request:

- Sending confirmation email.
- Generating invoices.
- Updating warehouse systems.
- Notifying fulfilment teams.
- Updating analytics.

This is where messaging helps.

[What Is RabbitMQ? Complete Beginner's Guide | Xcademia](https://images.openai.com/static-rsc-4/1pbkYB94VmaHSgOZ1ZtAIM10dibgeuRBDrxgz2zZ-vaGLhpduDWaMcEY-xvYddwerzWRdvgX0fKwFKR2bFT2jTbPRnNu11sdddVNYpS0tFyizduipvZEslKjfXb8GeVsitRa7qQWhuFhc2pVyUNrcncYRVHDMuujuhHdLCDq4JE?purpose=inline)

[xcademia.com](https://xcademia.com/insights/what-is-rabbitmq-a-beginner-s-guide-to-reliable-message-queuing?utm_source=chatgpt.com)

### **Event-driven workflow**

```
Order Service
     |
     v
MySQL Transaction
     |
     +---- Orders
     |
     +---- OrderItems
     |
     +---- Outbox Events
                |
                v
         Outbox Publisher
                |
                v
             RabbitMQ
                |
       +--------+--------+
       |        |        |
       v        v        v
     Email   Invoice  Fulfilment
     Worker  Worker   Worker
```

### **Events versus commands**

| Message           | Meaning                             |
| ----------------- | ----------------------------------- |
| `PlaceOrder`      | Request to perform an operation     |
| `OrderPlaced`     | Fact that an order has been placed  |
| `PaymentReceived` | Fact that payment has been received |
| `OrderShipped`    | Fact that an order has shipped      |

Events should be immutable records of what happened.

### **Reliability principles**

1. Use durable queues and persistent messages.
2. Acknowledge a message only after successful processing.
3. Use idempotency keys or event IDs.
4. Retry transient failures with bounded backoff and jitter.
5. Send poison messages to a dead-letter queue.
6. Record failures and provide operational visibility.
7. Make background processing safe when multiple worker replicas are running.

### **Failure scenario exercise**

Suppose the payment provider times out after a customer attempts payment.

Did the payment fail?

Not necessarily. The provider may have processed the payment but failed to return a response.

The system must query the provider using the original payment reference or idempotency key before attempting another charge.

This is why distributed workflows require careful recovery design.

# **8. Week 4 — Student squad assignments**

| Squad   | Responsibility                    | Final deliverable           |
| ------- | --------------------------------- | --------------------------- |
| Squad 1 | Product Expert + Shopping Advisor | Product comparison workflow |
| Squad 2 | Customer Support + RAG            | Policy-aware support agent  |
| Squad 3 | Coordinator + workflow state      | Multi-agent orchestration   |
| Squad 4 | Approval + RabbitMQ + QA          | Reliable order workflow     |

Every squad must integrate with the existing TransflowerShop application.

## **9. Week 4 Definition of Done**

**Agentic Commerce Acceptance Checklist**

0/10

At least three specialist agents have clear responsibilities

Coordinator validates and delegates agent tasks

Workflow state persists across application restarts

Customer can retrieve only their own workflow

Order proposal contains an exact snapshot

Approval is required before purchase

Changed prices or inventory require reapproval

RabbitMQ consumer handles retries and duplicate events

Failure scenarios are tested and documented

End-to-end shopping workflow is demonstrated

## **10. Mentor assessment**

| Assessment area                    | Weight |
| ---------------------------------- | ------ |
| Agent responsibility and contracts | 15%    |
| Orchestration and tool integration | 20%    |
| Durable workflow implementation    | 20%    |
| Approval and business security     | 20%    |
| Messaging and failure recovery     | 15%    |
| Demonstration and explanation      | 10%    |

Ask each student:

1. What is the difference between an LLM and an AI agent?
2. Why does a workflow need persistent state?
3. Why should an agent not directly place an order?
4. What is the difference between a command and an event?
5. How do we prevent duplicate order processing?
6. What happens if the application crashes after customer approval?

# **11. The FDE lesson**

Dear students,

We started this journey by building a simple shopping website.

We then introduced an AI assistant.

Now we are building a system that can coordinate multiple specialists, persist business progress, recover from failures and request human approval before consequential actions.

This is not just chatbot development.

It is workflow engineering.

Remember:

> The AI may suggest the next step, but the application controls the execution.
>
> The agent may prepare an order, but the customer approves it.
>
> The message broker may deliver an event more than once, but our business operation must remain safe.

**An intelligent system becomes an enterprise system only when it is reliable, secure, observable and recoverable.**

# **Next mission — Week 5: Quality Engineering, Security and Production Readiness**

Mission 23

Next week, we will test the entire solution as if real customers are going to use it.

[Blog List - Baytech Consulting](https://images.openai.com/static-rsc-4/jpBL9qTywUGSmH96AbzwV8s2KlJhAbXiXSLfL6eCVPE6kVQYJVTBykxisl9dhNIAT3YDKi4zEeqJcqwxbwmNOA1gKQn47yASZP-ePhHRGsEFryn5uYAqYSX32g8SJEefIwyAiH1zOetDZAHwb7grcqh8V30bZFqwEylWxuRG3Sc?purpose=inline)

[baytechconsulting.com](https://www.baytechconsulting.com/blog/page/1?utm_source=chatgpt.com)

We will cover:

1. Unit testing with xUnit.
2. Integration testing with WebApplicationFactory.
3. End-to-end testing with Playwright.
4. Python pytest automation.
5. API and database testing.
6. AI agent and RAG evaluation.
7. Prompt injection and authorization testing.
8. Load and performance testing.
9. OpenTelemetry, logs, metrics and traces.
10. Production readiness gates.

**Our goal: Do not just demonstrate that the application works. Prove that it continues to behave correctly when things go wrong.**