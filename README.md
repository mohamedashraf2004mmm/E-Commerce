# E-Commerce API

A RESTful e-commerce backend built with **ASP.NET Core 8**, organized into API, Application, Domain and Infrastructure layers. It covers the shopping flow from browsing products to paying with Stripe.

## Features

- **Product catalog** with filtering by brand and type, search, sorting and pagination
- **Shopping basket** stored in Redis
- **Authentication** with ASP.NET Core Identity and JWT bearer tokens
- **User profile** and shipping address management
- **Orders** with selectable delivery methods and order history
- **Payments** through Stripe Payment Intents, with webhook handling
- **Response caching** of the product list in Redis (90 seconds)
- **Swagger UI** for exploring the API in development

## Tech Stack

| Area | Technology |
|---|---|
| Framework | ASP.NET Core 8 Web API |
| Database | SQL Server, Entity Framework Core 8 |
| Cache and basket | Redis (StackExchange.Redis) |
| Auth | ASP.NET Core Identity, JWT |
| Payments | Stripe.net |
| Mapping | AutoMapper |
| API docs | Swashbuckle (Swagger) |

Patterns used: Repository, Unit of Work, Specification and Result.

## Project Structure

```
E-Commerce/                  API: controllers, attributes, startup, product images
E_Commerce.Application/      Services, DTOs, mapping profiles, specifications
E_Commerce.Domain/           Entities and repository contracts
E_Commerce.Infrastructure/   EF Core, migrations, Identity, Redis, Stripe
```

## Getting Started

### Prerequisites

- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- SQL Server
- Redis on `localhost:6379`
- A Stripe account with test keys

### Setup

1. Clone the repository:

   ```bash
   git clone https://github.com/mohamedashraf2004mmm/E-Commerce.git
   cd E-Commerce
   ```

2. Check the connection strings in `E-Commerce/appsettings.json`.

3. Set your secrets with user secrets:

   ```bash
   cd E-Commerce
   dotnet user-secrets set "JWT:SecretKey" "<long-random-key>"
   dotnet user-secrets set "Stripe:SecretKey" "<sk_test_...>"
   dotnet user-secrets set "Stripe:WebhookSecret" "<whsec_...>"
   ```

4. Run the API:

   ```bash
   dotnet run --launch-profile https
   ```

5. Open Swagger at `https://localhost:7091/swagger`.

Database migrations are applied automatically on startup.

### Seed Data

On first run, the app creates the `Admin` and `SuperAdmin` roles and a default administrator (see `IdentityDataSeeder.cs`). Change these credentials before deploying.

Catalog seeding expects `brands.json`, `types.json`, `products.json` and `delivery.json` in a `DataSeed` folder inside the build output directory. These files are not in the repository, so add them to get sample data.

### Stripe Webhooks (local)

```bash
stripe listen --forward-to https://localhost:7091/api/payment/webhook
```

Use the signing secret it prints as `Stripe:WebhookSecret`.

## API Endpoints

🔒 = requires `Authorization: Bearer <token>`

### Authentication

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/authentication/register` | Create an account |
| POST | `/api/authentication/login` | Log in and get a token |
| GET | `/api/authentication/emailexists?email=` | Check whether an email is registered |
| GET | `/api/authentication/profile` 🔒 | Get the current user |
| GET | `/api/authentication/address` 🔒 | Get the saved address |
| PUT | `/api/authentication/address` 🔒 | Create or update the address |

### Products

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/products` | List products |
| GET | `/api/products/{id}` 🔒 | Get one product |
| GET | `/api/products/brands` | List brands |
| GET | `/api/products/types` | List types |

Query parameters for `GET /api/products`:

| Parameter | Description |
|---|---|
| `brandId`, `typeId` | Filter by brand or type |
| `searchValue` | Search term |
| `sort` | `NameAsc`, `NameDesc`, `PriceAsc`, `PriceDesc` |
| `pageIndex` | Page number (default 1) |
| `pageSize` | Items per page (default 5, max 10) |

### Basket

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/baskets/{id}` | Get a basket |
| POST | `/api/baskets` | Create or update a basket |
| DELETE | `/api/baskets/{id}` | Delete a basket |

### Orders

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/orders/deliverymethods` | List delivery methods |
| POST | `/api/orders` 🔒 | Create an order |
| GET | `/api/orders` 🔒 | List your orders |
| GET | `/api/orders/{id}` 🔒 | Get one of your orders |

### Payment

| Method | Endpoint | Description |
|---|---|---|
| POST | `/api/payment/{basketId}` 🔒 | Create or update a payment intent |
| POST | `/api/payment/webhook` | Receive Stripe events |

## Checkout Flow

1. Register or log in.
2. Create a basket that includes a `deliveryMethodId`.
3. Create a payment intent for the basket.
4. Create the order with the basket ID, delivery method and shipping address.
5. Confirm the payment on the client using the returned `clientSecret`.
6. Stripe calls the webhook, which updates the order status.

## Author

**Mohamed Ashraf** ([@mohamedashraf2004mmm](https://github.com/mohamedashraf2004mmm))
