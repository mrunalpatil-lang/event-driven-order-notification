# ﻿Event-Driven Order & Notification System (.NET 8)
=======

## Overview

This repository contains a simple **event-driven microservices system** implemented using **.NET 8**, **SQL Server**, and **RabbitMQ**.

The system demonstrates how independent services communicate asynchronously using events while maintaining **data consistency**, **idempotency**, and **clear service boundaries**.

---

## Problem Statement (Assignment Summary)

- Build an **Order Service** that exposes REST APIs to create and retrieve orders.
- Publish an **OrderCreated** event when an order is created.
- Build a **Notification Service** that consumes the event and records a notification (email delivery is simulated).
- Ensure **idempotency** at both API and event-processing levels.
- Provide a **Dockerized setup** to run the full system end-to-end.

---

## Architecture

Client → Order Service → RabbitMQ → Notification Service


### Event-Driven Architecture
Services communicate asynchronously via RabbitMQ instead of direct HTTP calls.

### Service Isolation
Each service owns its own business logic and persistence.

### Database-per-Service (Logical)
A single SQL Server instance hosts two logical databases:
- OrderDb
- NotificationDb

### Idempotency
- **Order Service**: API-level idempotency using `Idempotency-Key`. 
- **Event Publishing Semantics**: Event publishing is best-effort. If an order is created but the `OrderCreated` event fails to publish (e.g., due to temporary broker unavailability), the system logs the failure to ensure the database transaction is not rolled back. 
- **Notification Service**: Event-level idempotency using `EventId`. Duplicate events are safely detected and ignored.

---

## Technology Stack

- .NET 8 (ASP.NET Core)
- Entity Framework Core
- SQL Server 2022
- RabbitMQ (with Management UI)
- Docker & Docker Compose

---

## Running with Docker

### Start the system

docker compose up --build

## Startup Order Note
On first startup, SQL Server and RabbitMQ may take time to initialize.

## If application services fail initially:
docker compose up sqlserver rabbitmq

(wait ~20–30 seconds)
docker compose up order-service notification-service

### Service URLs

Order Swagger: http://localhost:5001/swagger
Notification Swagger: http://localhost:5002/swagger
RabbitMQ UI: http://localhost:15672 (guest / guest)

### Database Initialization
EF Core migrations run automatically on startup:
dbContext.Database.Migrate();

### Docker Notes
Docker volumes persist SQL Server data.
To reset all persisted data:

docker volume prune -f

### View logs
docker logs order-service
docker logs notification-service

### Assumptions & Simplifications
Email delivery is simulated.
Authentication and authorization are out of scope.
Retry / Dead-Letter Queue is not implemented.

### Stopping the System
docker compose down
