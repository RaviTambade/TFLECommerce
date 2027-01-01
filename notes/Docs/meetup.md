# **Transflower Customer Meeting – Forward Deployed Engineering (FDE) Mindset**

**Theme: Understand the Customer's Business → Identify the Problem → Design the Solution → Build → Deploy → Collect Feedback**

The meeting with Nikita, Sanika, Shruti, Hrishikesh provides an opportunity for Transflower to demonstrate a Forward Deployed Engineering approach.

An FDE does not simply collect requirements and start coding. An FDE works closely with the customer, understands the actual business workflow, identifies operational challenges, and converts business needs into working software.

## **1. Understanding the customer's business requirements**

Based on the shared meeting notes, the initial customer-facing application needs the following features.

| Business requirement   | Application functionality                  |
| ---------------------- | ------------------------------------------ |
| Customer contact login | Mobile number/contact-based authentication |
| Account creation       | Customer registration                      |
| Location mapping       | Google Maps integration                    |
| Personal details       | Customer profile management                |
| Admin location         | Location configuration and administration  |
| Application guidance   | Customer onboarding and assistance         |
| Pack sizes             | Product quantity selection                 |

## **2. Understanding product pack sizes**

The customer has specified four available pack sizes:

# **6**

**Small**

Units per pack

# **12**

**Medium**

Units per pack

# **30**

**Large**

Units per pack

# **100**

**Bulk**

Units per pack

From an engineering perspective, these should be configurable product-pack options rather than hardcoded values.

For example:

```plaintext
Product
   |
   +---- Pack Size: 6
   |
   +---- Pack Size: 12
   |
   +---- Pack Size: 30
   |
   +---- Pack Size: 100
```

Important business questions:

- Can customers purchase multiple packs?
- Can customers combine different pack sizes in one order?
- Are pack prices different?
- Are pack sizes fixed or configurable by the administrator?
- Is there a minimum order quantity?

## **3. FDE approach – Converting requirements into a solution**

## **Customer-driven engineering lifecycle**

1. **Discover**

   Understand customer journeys, business rules, users and operational challenges.
2. **Define**

   Convert discussions into user stories, workflows and acceptance criteria.
3. **Design**

   Create application architecture, database schema, APIs and UI wireframes.
4. **Develop**

   Build a working application incrementally.
5. **Deploy**

   Release an MVP and onboard actual customers.
6. **Observe and Improve**

   Collect customer feedback, monitor usage and improve the product.

## **4. Proposed MVP architecture**

For the first implementation, Transflower can consider a React + ASP.NET Core + SQL database architecture.

```plaintext
             CUSTOMER
                |
                v
       React Customer Application
                |
                v
        ASP.NET Core Web API
                |
       +--------+---------+
       |        |         |
       v        v         v
    Account  Customer   Location
    Service  Service    Service
       |        |         |
       +--------+---------+
                |
                v
          SQL Database

       External Integrations
                |
          +-----+------+
          |            |
          v            v
       Google Maps   SMS / OTP
```

Suggested initial modules:

1. Authentication and Customer Registration
2. Customer Profile Management
3. Location and Address Management
4. Google Maps Integration
5. Product and Pack Size Management
6. Customer Guidance
7. Admin Dashboard

## **5. Transflower classroom discussion – FDE thinking**

As a mentor, I would ask the development team:

**Mentor:** Nikita has explained the application features. Should we immediately start developing the login page?

**Student:** No, Sir. We should first understand the complete customer journey.

**Mentor:** Correct. What happens after a customer creates an account?

**Student:** The customer may provide personal details and location information.

**Mentor:** Good. Why do we need Google Maps?

**Student:** To identify customer locations and help with location-based operations.

**Mentor:** Excellent. Now consider pack sizes. Why should we understand the business rules behind 6, 12, 30 and 100?

**Student:** Because pack sizes influence product selection, pricing, inventory and order processing.

**Mentor:** Exactly! We are not merely developing screens. We are engineering a business solution.

## **6. Suggested next steps for Transflower**

| Priority | Deliverable                            |
| -------- | -------------------------------------- |
| 1        | Customer journey and workflow document |
| 2        | Detailed requirement specification     |
| 3        | UI wireframes                          |
| 4        | Database design                        |
| 5        | API contract                           |
| 6        | Working customer registration MVP      |
| 7        | Google Maps integration                |
| 8        | Pack-size and product selection        |
| 9        | Customer pilot and feedback            |

## **7. The Transflower FDE philosophy**

> A traditional developer asks: "What feature should I code?"
>
> A Forward Deployed Engineer asks: "What business problem are we solving, who is experiencing it, and how will we know our solution works?"

This is an important learning opportunity for Transflower students.

They should participate in customer meetings, listen to business conversations, ask meaningful questions, translate requirements into engineering decisions, and demonstrate working solutions.

**The real outcome of this meeting should not be a list of screens. It should be a validated understanding of the customer's business workflow and a working MVP that solves an actual customer problem.**

*Note: This analysis is based on the meeting excerpt you shared; I could not retrieve the complete Google Docs transcript through the available document connection.*






# **Transflower Customer Meeting – Part 2**

## **From Customer Requirements to a Business-Ready E-Commerce Solution**

TRANSFLOWER LEARNING PVT. LTD. · FORWARD DEPLOYED ENGINEERING (FDE) · CUSTOMER ENGAGEMENT

**Meeting participants:** Ravi Tambade, Nikita Bansode, Hrishikesh Salunkhe, Sanika Bhor and development team.

**Meeting objective:** Understand the customer's complete e-commerce business workflow, validate application functionality, and identify the engineering work required to deliver a usable business solution.

The second part of the discussion moves beyond customer registration and product pack selection. It explores the complete e-commerce lifecycle: customer acquisition, shopping, checkout, payment, order processing, inventory, delivery scheduling, administration and reporting.

## **1. Understanding the complete business workflow**

From the customer discussion, we can identify three major application areas.

## **Three application perspectives**


**1. Customer Application**

Registration, login, product browsing, pack selection, cart, checkout, payments and order tracking.


**2. Admin Application**

Customer management, products, inventory, delivery areas, orders, payments and operations.


**3. Delivery Application**

Assigned deliveries, delivery schedules, order status updates and delivery confirmation.

## **2. Landing page and customer acquisition**

**Discussion: 00:10:15**

Ravi Tambade discussed the landing page and its business communication requirements. The landing page is not simply a welcome screen. It is the customer's first interaction with the business.

Proposed features:

- About Us
- Contact Us
- E-commerce application introduction
- Customer registration and login
- Customer mobile number collection
- Application guidance
- Shopping application entry point

**FDE perspective:**

We should understand how the business intends to acquire customers.

Questions for the customer:

1. Can visitors browse products without registration?
2. Is mobile number collection mandatory?
3. Should the landing page display promotional offers?
4. Does the business want to measure visitor-to-registration conversion?

An important distinction: collecting a visitor's mobile number and creating a verified customer account are two different business operations.

## **3. Shopping cart and order summary**

**Discussion: 00:10:15 – 00:15:06**

The shopping application should provide customers with a clear view of their selected products and order information.

Expected functionality:

- Display available products.
- Select product pack sizes.
- Add products to cart.
- Increase or decrease quantities.
- Remove items.
- Display item-wise prices.
- Calculate order subtotal.
- Display applicable charges.
- Show the final payable amount.

Example:

**Customer shopping cart**

**Product A**

Pack size: 12 units

**₹600**

**Product B**

Pack size: 30 units

**₹900**

Subtotal

₹1,500

Delivery charges

₹50

**Total payable**

# **₹1,550**

Illustrative order summary

From an engineering perspective, this introduces important concepts:

- Shopping Cart data structure
- Product and pricing entities
- Quantity management
- Order calculation
- Server-side price validation

The frontend must never be treated as the trusted source of final order prices.

## **4. Checkout and order processing**

**Discussion: 00:15:06**

Ravi Tambade and Hrishikesh Salunkhe discussed checkout functionality.

The customer checkout journey can be represented as follows:

```plaintext
       CUSTOMER CART
             |
             v
       Review Items
             |
             v
      Remove / Modify
             |
             v
     Delivery Address
             |
             v
    Delivery Schedule
             |
             v
       Order Review
             |
             v
      Payment Gateway
             |
             v
     Order Confirmation
             |
             v
       Order Tracking
```

Important checkout functionalities:

1. Remove items from cart.
2. Enter or select delivery address.
3. Review product and order details.
4. Display total payable amount.
5. Integrate payment gateway.
6. Generate order confirmation.
7. Track order status.

**Mentor's observation:**

An order and a payment are not the same thing.

A customer may create an order, but the payment may fail. Therefore, order status and payment status should be maintained independently.

## **5. Admin application – Business operations management**

**Discussion: 00:15:06 – 00:19:43**

One of the important parts of the meeting was the discussion around administrator responsibilities.

The administrator is responsible for managing the complete business operation.

| Admin module          | Responsibilities            |
| --------------------- | --------------------------- |
| User Management       | Customer accounts and users |
| Operations Management | Business operations         |
| Customer Management   | Customer profiles           |
| Product Management    | Product information         |
| Inventory Management  | Available stock             |
| Delivery Area         | Serviceable locations       |
| Order Management      | Orders and processing       |
| Status Tracking       | Upcoming and current orders |
| Delivery Management   | Delivery assignments        |

### **Proposed admin dashboard**

**Business operations dashboard**

Customer accounts

# **120**

Total orders

# **85**

Pending orders

# **18**

Delivered orders

# **67**

Illustrative dashboard figures, not actual customer data.

## **6. Order status and service location management**

**Discussion: 00:19:43**

This discussion introduces two important business concepts:

- Order lifecycle management.
- Location-based service management.

### **Proposed order lifecycle**

```plaintext
        ORDER PLACED
              |
              v
        ORDER CONFIRMED
              |
              v
        ORDER ACCEPTED
              |
              v
        PREPARATION
              |
              v
        READY FOR DISPATCH
              |
              v
        OUT FOR DELIVERY
              |
              v
          DELIVERED
```

Additional exception states should be considered:

- Payment Failed
- Cancelled
- Delivery Failed
- Returned, if applicable

### **Service location management**

Not every customer may be eligible for delivery.

Therefore, the system must identify whether a customer's address falls within an approved service area.

```plaintext
       CUSTOMER ADDRESS
               |
               v
        GOOGLE MAPS API
               |
               v
       LOCATION COORDINATES
               |
               v
       SERVICE AREA CHECK
               |
         +-----+-----+
         |           |
         v           v
       Valid       Invalid
         |           |
         v           v
     Continue    Not Serviceable
     Shopping
```

**FDE question:** Is the service area determined by PIN code, predefined delivery zones, geographical boundaries or a combination?

This decision influences database design and location validation.

## **7. Inventory, payment and predefined delivery schedules**

**Discussion: 00:23:30**

This is a particularly important business rule discovered during the conversation.

The customer does not have the freedom to select any delivery date.

Instead, the business determines delivery days according to a predefined schedule, such as Wednesday or Thursday.

**Business-controlled delivery scheduling**

# **Wednesday**

Scheduled

# **Thursday**

Scheduled

Example of predefined business delivery days.

This is an important distinction in product design.

A traditional e-commerce application may allow customers to select any available delivery date.

But this business follows a different model: the business controls the delivery schedule.

The software must implement the business rule rather than copy a generic e-commerce workflow.

### **Engineering implications**

We need to introduce:

- Delivery Schedule Management
- Service Area Mapping
- Order-to-Delivery Schedule Mapping
- Inventory Availability
- Delivery Capacity Management

For example:

```plaintext
Customer Order
      |
      v
Service Location
      |
      v
Delivery Schedule
      |
      v
Wednesday / Thursday
      |
      v
Delivery Assignment
```

A further question to clarify is whether the delivery schedule depends on the customer's PIN code, order date, product availability or a combination.

## **8. Customer registration and OTP authentication**

**Discussion: 00:28:42**

Hrishikesh Salunkhe explained the registration and login process.

Customer information includes:

- First Name
- Last Name
- Mobile Number
- OTP Verification

### **Registration workflow**

```plaintext
        CUSTOMER
            |
            v
      Enter First Name
            |
            v
       Enter Last Name
            |
            v
       Mobile Number
            |
            v
        Generate OTP
            |
            v
       Verify OTP
            |
            v
     Create Customer Account
            |
            v
       Login Successful
```

Engineering concepts introduced:

- Authentication
- OTP generation and validation
- SMS integration
- User profile management
- Session/token management
- Security and rate limiting

## **9. Payment gateway and SMS integration**

**Discussion: 00:32:16**

Sanika Bhor presented the integration requirements.

Two external integrations are important.

| Integration     | Purpose                     |
| --------------- | --------------------------- |
| Payment Gateway | Online payment processing   |
| SMS Gateway     | OTP and order notifications |

### **Payment workflow**

```plaintext
Customer
   |
   v
Checkout
   |
   v
Create Order
   |
   v
Payment Gateway
   |
   +------ Payment Successful
   |              |
   |              v
   |        Confirm Payment
   |              |
   |              v
   |         Order Processing
   |
   +------ Payment Failed
                  |
                  v
             Retry / Handle
```

The engineering team should also consider payment callbacks, webhook verification, duplicate payment prevention and reconciliation.

### **SMS notification examples**

- OTP verification.
- Registration confirmation.
- Order confirmation.
- Payment confirmation.
- Order dispatch.
- Delivery completion.

## **10. Delivery management and weekly reports**

**Discussion: 00:37:21**

Sanika Bhor introduced weekly reporting and delivery-boy functionality.

The delivery person should be able to:

- View assigned orders.
- View customer delivery addresses.
- View order details.
- Update delivery status.
- Mark orders as delivered.

The administrator should be able to review weekly delivery reports.

### **Delivery workflow**

```plaintext
       ADMIN
         |
         v
    Assign Orders
         |
         v
    Delivery Person
         |
         v
    View Assigned Orders
         |
         v
    Visit Customer
         |
         v
    Mark as Delivered
         |
         v
    Update Database
         |
         v
    Admin Dashboard
```

An important requirement to clarify is whether delivery confirmation requires an OTP, customer acknowledgement, photograph or simply a delivery person's status update.

# **11. Consolidated application architecture**

After combining both parts of the customer discussion, we can identify the following solution architecture.

## **E-Commerce Business Solution**

**Presentation Layer**

Customer Web/Mobile App · Admin Dashboard · Delivery App

**ASP.NET Core Web API**

Authentication · Authorization · Validation · Business Rules

Customer Management

Product Management

Shopping Cart

Order Management

Payment Management

Inventory Management

Delivery Management

Reporting

**Data Layer**

SQL Database · Customer · Product · Order · Payment · Inventory · Delivery

**External Integrations**

Google Maps

SMS / OTP

Payment Gateway

Notifications

# **12. Database design – What should students identify?**

The meeting provides enough information to start identifying the major business entities.

| Entity / Table     | Responsibility              |
| ------------------ | --------------------------- |
| Customers          | Customer profiles           |
| Users              | Authentication and roles    |
| Addresses          | Customer delivery addresses |
| ServiceAreas       | Delivery locations          |
| Products           | Product catalogue           |
| PackSizes          | 6, 12, 30, 100              |
| Inventory          | Available stock             |
| ShoppingCarts      | Customer shopping sessions  |
| CartItems          | Selected products           |
| Orders             | Order master                |
| OrderItems         | Individual order products   |
| Payments           | Payment transactions        |
| DeliverySchedules  | Business delivery calendar  |
| Deliveries         | Delivery assignments        |
| OrderStatusHistory | Status audit trail          |

One important design decision: keep `OrderStatusHistory` rather than just overwriting the current order status. This gives the business an audit trail of order processing.

# **13. Suggested Transflower development sprints**

Based on the discussed scope, I would organize the development work into incremental sprints.

| Sprint   | Deliverable                                      |
| -------- | ------------------------------------------------ |
| Sprint 1 | Landing page, registration, OTP login            |
| Sprint 2 | Customer profile, Google Maps, service areas     |
| Sprint 3 | Product catalogue, pack sizes, inventory         |
| Sprint 4 | Shopping cart and order summary                  |
| Sprint 5 | Checkout, payment gateway                        |
| Sprint 6 | Order processing and delivery scheduling         |
| Sprint 7 | Admin dashboard and delivery management          |
| Sprint 8 | SMS integration, reports, testing and deployment |

These are proposed development increments, not confirmed customer commitments.

# **14. Mentor's classroom discussion – Think like an FDE**

Imagine Transflower students are sitting in front of the customer.

**Mentor:** We have received requirements for an e-commerce application. Should we start creating React components?

**Student:** Sir, first we should understand the business workflow.

**Mentor:** Correct. Suppose the customer asks for Wednesday and Thursday delivery only. What should we do?

**Student:** We should implement a configurable delivery scheduling module.

**Mentor:** Good. What happens if a customer makes a payment but the payment gateway does not send a confirmation?

**Student:** We need payment reconciliation and webhook handling.

**Mentor:** Excellent. What happens if inventory is insufficient after the customer places an order?

**Student:** We need inventory validation and stock reservation rules.

**Mentor:** Exactly! This is the difference between writing code and engineering a business solution.

# **15. Important questions Transflower should take back to the customer**

Before finalizing the technical design, the team should clarify these business rules.

| Area           | Question                                                     |
| -------------- | ------------------------------------------------------------ |
| Pack sizes     | Are 6, 12, 30 and 100 fixed options?                         |
| Pricing        | Does each pack have a different price?                       |
| Inventory      | Is stock managed by product or by pack size?                 |
| Delivery       | Are Wednesday and Thursday delivery days configurable?       |
| Location       | Is serviceability determined by PIN code or map coordinates? |
| Payment        | Which payment gateway is preferred?                          |
| Failed payment | Should customers be allowed to retry?                        |
| Cancellation   | Until which order status can customers cancel?               |
| Delivery       | How does the delivery person confirm completion?             |
| Reports        | Which weekly business metrics are important?                 |

## **16. The real FDE learning opportunity for Transflower students**

I would like to emphasize one important point.

This customer engagement is not just an opportunity to develop an e-commerce application.

It is an opportunity for students to experience the complete software engineering lifecycle.

They have to learn how to:

1. Participate in customer conversations.
2. Understand business terminology.
3. Identify business entities.
4. Draw workflows and process diagrams.
5. Convert requirements into user stories.
6. Design database relationships.
7. Define APIs and application boundaries.
8. Develop frontend and backend modules.
9. Integrate third-party services.
10. Test the solution with actual business scenarios.
11. Deploy and demonstrate working software.
12. Collect feedback and continuously improve.

# **Transflower FDE Philosophy**

**Don't start with technology. Start with the customer's business.**

Customer Conversation → Business Understanding → Engineering Design → Working Software → Customer Feedback → Business Value.

*A good developer delivers features. A good engineer delivers solutions. A Forward Deployed Engineer takes ownership of the customer's problem until the solution works in the real business environment.*

