# Event-Driven Order & Notification System (.NET 8)

## Overview
This repository contains a simple **event-driven microservices system** implemented using **.NET 8**, **SQL Server**, and **RabbitMQ**.

The system demonstrates how independent services communicate asynchronously using events while maintaining **data consistency**, **idempotency**, and **clear service boundaries**.

It consists of two services:
* **OrderService** → REST API to create and read orders, publishes `OrderCreated` events.
* **NotificationService** → Consumes events, simulates email delivery, and persists notification history.

---

## Architecture
`Client` → `Order Service` → `RabbitMQ` → `Notification Service`

### Service Isolation
Each service owns its own business logic and persistence. A single SQL Server instance hosts two logical databases (`OrderDb` and `NotificationDb`). Services communicate asynchronously via RabbitMQ instead of direct HTTP calls.

---

## Data Models

**Order (OrderService)**
* `Id` (GUID, generated)
* `CustomerEmail` (string, required)
* `ProductCode` (string, required)
* `Quantity` (int, required, >0)
* `CreatedAt` (timestamp, default = now)

**Notification (NotificationService)**
* `Id` (GUID, generated)
* `EventId` (GUID, unique constraint)
* `OrderId` (GUID, required)
* `Type` (string, e.g. ORDER_CREATED)
* `Delivered` (boolean, required)
* `ErrorMessage` (string, optional)
* `CreatedAt` (timestamp, default = now)

---

## REST API Endpoints

**OrderService**
* `POST /api/orders` → Create order
* `GET /api/orders` → Get all orders
* `GET /api/orders/{id}` → Get order by ID

**NotificationService**
* `GET /api/notifications` → Get all notifications
* `GET /api/notifications/{id}` → Get notification by ID
* `GET /api/notifications?orderId={id}` → Filter notifications by orderId

---

## Event Contract: `OrderCreated`
```json
{
  "eventId": "3fa85f64-5717-4562-b3fc-2c963f66afa6",
  "occurredAt": "2026-05-05T12:00:00Z",
  "orderId": "f8ec8049-a91f-4d92-80da-42ce7efd0794",
  "customerEmail": "customer@example.com",
  "productCode": "ABC123",
  "quantity": 2
}```


## Resiliency & Error Handling Strategy

OrderService → Publish Failure
API Idempotency: The API enforces idempotency using an Idempotency-Key header. Duplicate requests return the existing order without reprocessing.

Broker Unavailability: Event publishing is best-effort. If RabbitMQ is down, the system persists the order in the database and logs the broker failure to ensure the database transaction is not rolled back. (Note: In a true production environment, a Transactional Outbox pattern would be implemented here for guaranteed delivery).

NotificationService → Event Consumption
Event Idempotency: Each event carries a unique EventId. The NotificationService enforces a unique constraint on this field in the database, safely detecting and ignoring duplicate events.

Processing Failures: If event processing fails during execution, exceptions are caught and logged to prevent the RabbitMQ consumer from crashing.

## Running the System
Start the system
docker compose up --build
Services included:

order-service (ASP.NET Core, SQL Server)

notification-service (ASP.NET Core, SQL Server)

rabbitmq (message broker)

sqlserver (databases)

## Startup Notes
On first startup, SQL Server and RabbitMQ may take time to initialize. EF Core migrations run automatically.
If application services fail initially due to a race condition with RabbitMQ, start the infrastructure first:
docker compose up sqlserver rabbitmq -d
# wait ~20–30 seconds, then:
docker compose up order-service notification-service
Service URLs
Order Swagger: http://localhost:5001/swagger

Notification Swagger: http://localhost:5002/swagger

RabbitMQ UI: http://localhost:15672 (guest / guest)

(To view logs: docker logs order-service or docker logs notification-service)

## cURL Testing Examples

## OrderService
1. Create valid order (Note the required Idempotency-Key header)
curl -X POST http://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: my-unique-key-123" \
  -d '{"customerEmail":"test@example.com","productCode":"ABC123","quantity":2}'

2. Create invalid order (Fast-fails via FluentValidation because quantity <= 0)
curl -X POST http://localhost:5001/api/orders \
  -H "Content-Type: application/json" \
  -H "Idempotency-Key: my-unique-key-124" \
  -d '{"customerEmail":"test@example.com","productCode":"ABC123","quantity":0}'

3. Get all orders
curl http://localhost:5001/api/orders

## NotificationService
4. Get all notifications
curl http://localhost:5002/api/notifications

5. Get notifications for a specific order
curl http://localhost:5002/api/notifications?orderId={insert-order-guid-here}

