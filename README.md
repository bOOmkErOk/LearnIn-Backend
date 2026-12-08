# LearnIn — Creator-Subscription EdTech SaaS (Backend)

A full-stack creator-monetization SaaS platform built with **.NET 10**, **Clean Architecture**, **CQRS (MediatR)**, **HotChocolate GraphQL**, and **Stripe Checkout**. Instead of per-course purchases, students subscribe monthly to an individual creator to unlock their entire course catalog, while creators retain 85–90% of subscription revenue.

---

## Architecture & Tech Stack

- **Framework:** ASP.NET Core (.NET 10)
- **Architecture:** Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Api`)
- **CQRS Split:**
  - **Mutations:** REST Controllers + **MediatR** commands (`CreateCourse`, `AddLesson`, `CreateSubscription`, etc.) with custom `Result<T>` error handling.
  - **Queries:** **HotChocolate GraphQL** (`/graphql`) with cursor pagination (`[UsePaging]`), filtering (`[UseFiltering]`), and context-aware access control.
- **Database & ORM:** SQL Server + **Entity Framework Core** (Code-First)
- **Authentication & Security:** JWT Bearer authentication, **BCrypt** password hashing, and 6-digit expiring **SMTP email verification**.
- **Payments:** **Stripe Checkout** sessions + cryptographic **Stripe Webhook** verification (`checkout.session.completed`) to fulfill subscriptions automatically.
- **Media Streaming:** Multipart `IFormFile` video uploads served via static file byte-range streaming.

---

## Core Features

- **Role-Based Creator Onboarding:** Any verified user can upgrade to a `Teacher` role and publish courses and ordered video lessons.
- **Creator-Level Monthly Subscriptions:** Subscribing to a teacher unlocks every current and future course published by that creator for 30 days.
- **Automated Payment Fulfillment:** Stripe Checkout sessions pass user and creator metadata to a verified webhook handler that provisions the subscription and credits the creator's balance.
- **Protected Curriculum Delivery:** GraphQL resolvers verify active subscription dates or creator ownership before returning protected lesson video URLs.

---

## Local Setup

### 1. Prerequisites
- [.NET 10 SDK](https://microsoft.com)
- SQL Server (LocalDB or SQL Server Express)
- [Stripe CLI](https://stripe.com) (for local webhook forwarding)

### 2. Configure `LearnIn.Api/appsettings.Development.json`
Create `appsettings.Development.json` inside `LearnIn.Api` (ignored by Git):

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost;Database=LearnInDb;Trusted_Connection=True;TrustServerCertificate=True;"
  },
  "Jwt": {
    "Key": "YOUR_SUPER_SECRET_JWT_KEY_MIN_32_CHARS",
    "Issuer": "LearnIn",
    "Audience": "LearnInClient"
  },
  "Stripe": {
    "SecretKey": "sk_test_...",
    "WebhookSecret": "whsec_..."
  },
  "Smtp": {
    "Host": "https://gmail.com",
    "Port": 587,
    "Email": "your-email@gmail.com",
    "Password": "your-app-password"
  }
}
```

### 3. Apply Migrations & Run the API
```bash
dotnet ef database update --project LearnIn.Infrastructure --startup-project LearnIn.Api
dotnet run --project LearnIn.Api
```
The API and GraphQL playground run at `http://localhost:5205` (`/swagger` and `/graphql`).

### 4. Forward Local Stripe Webhooks
```bash
stripe listen --forward-to http://localhost:5205/api/payments/webhook --events checkout.session.completed
```
