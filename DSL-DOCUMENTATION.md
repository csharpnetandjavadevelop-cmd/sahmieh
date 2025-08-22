# Generic CRUD DSL Documentation

## Version 2.0.0

### Table of Contents
1. [Introduction](#introduction)
2. [Key Features](#key-features)
3. [Architecture Support](#architecture-support)
4. [DSL Structure](#dsl-structure)
5. [Usage Guide](#usage-guide)
6. [Best Practices](#best-practices)
7. [Examples](#examples)
8. [Stack Configurations](#stack-configurations)

---

## Introduction

This Generic CRUD DSL (Domain Specific Language) is a comprehensive, enterprise-grade solution for generating production-ready CRUD applications following industry best practices and architectural patterns. Designed by and for CTOs, it supports multiple technology stacks while maintaining consistency in architectural patterns.

### Design Philosophy

- **Domain-Driven Design (DDD)**: First-class support for aggregates, entities, value objects, and domain events
- **Clean Architecture**: Clear separation of concerns across layers
- **CQRS Pattern**: Command and Query separation for scalability
- **Event-Driven Architecture**: Support for domain events, integration events, and event sourcing
- **Test-Driven Development**: Automatic test generation for all layers
- **Security First**: Built-in authentication, authorization, and encryption support

---

## Key Features

### 🏗️ Architecture Patterns
- **Clean Architecture** with proper layer separation
- **Domain-Driven Design** with tactical patterns
- **CQRS** with separate read/write models
- **Event Sourcing** (optional)
- **Repository Pattern** with Unit of Work
- **Specification Pattern** for complex queries
- **Mediator Pattern** for decoupling

### 🔧 Technical Features
- **Multi-Stack Support**: .NET, Java, Node.js, Python
- **Database Agnostic**: SQL Server, PostgreSQL, MySQL, MongoDB
- **Caching Strategy**: Redis with L1/L2 cache levels
- **API Versioning**: URL, Header, or Query parameter based
- **Security**: JWT, OAuth2, Role-based/Policy-based authorization
- **Monitoring**: Health checks, metrics, distributed tracing
- **Documentation**: Auto-generated Swagger/OpenAPI specs

### 📦 Generated Components
- **Domain Layer**: Entities, Value Objects, Aggregates, Domain Events, Specifications
- **Application Layer**: Commands, Queries, Handlers, Validators, DTOs, Mappers
- **Infrastructure Layer**: Repositories, DbContext, Migrations, External Services
- **Presentation Layer**: REST Controllers, GraphQL Resolvers, gRPC Services
- **Cross-Cutting**: Logging, Caching, Security, Exception Handling
- **Tests**: Unit Tests, Integration Tests, E2E Tests

---

## Architecture Support

### Supported Architectures

#### 1. Clean Architecture
```
├── Domain (Core)
├── Application
├── Infrastructure
└── Presentation (API)
```

#### 2. Hexagonal Architecture (Ports & Adapters)
```
├── Domain
├── Application
│   ├── Ports (Interfaces)
│   └── Use Cases
└── Adapters
    ├── Primary (Controllers, CLI)
    └── Secondary (Database, External Services)
```

#### 3. Onion Architecture
```
├── Domain Model
├── Domain Services
├── Application Services
└── Infrastructure
```

#### 4. Microservices Architecture
- Service boundaries based on bounded contexts
- Inter-service communication via events/messages
- Distributed transactions with Saga pattern
- Service discovery and API gateway support

---

## DSL Structure

### Root Configuration

```json
{
  "$schema": "https://crud-dsl.org/schemas/v2.0.0/schema.json",
  "version": "2.0.0",
  "metadata": {
    "project": "ProjectName",
    "description": "Project Description",
    "author": "Author Name",
    "tags": ["tag1", "tag2"]
  },
  "stack": {
    "technology": "dotnet|java|nodejs|python",
    "version": "8.0",
    "frameworks": {...}
  },
  "architecture": {
    "pattern": "clean-architecture|hexagonal|onion",
    "style": "domain-driven-design|data-driven",
    "patterns": {
      "cqrs": { "enabled": true },
      "eventDriven": { "enabled": true },
      "repository": { "pattern": "generic" }
    }
  }
}
```

### Entity Definition

```json
{
  "name": "EntityName",
  "type": "aggregateRoot|entity|valueObject",
  "domain": "BoundedContext",
  "features": {
    "softDelete": true,
    "auditable": true,
    "versioning": true,
    "cacheable": true
  },
  "properties": [...],
  "relationships": [...],
  "methods": [...],
  "businessRules": [...],
  "specifications": [...]
}
```

### Property Types

- **Primitive Types**: `string`, `int`, `long`, `decimal`, `bool`, `DateTime`, `Guid`
- **Value Objects**: Custom immutable types with business logic
- **Enumerations**: Strongly-typed enums with descriptions
- **Collections**: `List<T>`, `Set<T>`, `Dictionary<K,V>`

### Relationship Types

- **One-to-One**: Direct association
- **One-to-Many**: Parent-child relationship
- **Many-to-One**: Foreign key reference
- **Many-to-Many**: Junction table

### Business Rules

```json
{
  "name": "RuleName",
  "type": "uniqueness|required|range|custom",
  "field": "FieldName",
  "errorMessage": "Custom error message"
}
```

---

## Usage Guide

### Step 1: Define Your DSL

Create a `domain.dsl.json` file:

```json
{
  "$schema": "https://crud-dsl.org/schemas/v2.0.0/schema.json",
  "version": "2.0.0",
  "metadata": {
    "project": "MyProject"
  },
  "entities": [
    {
      "name": "Customer",
      "type": "aggregateRoot",
      "properties": [
        {
          "name": "Id",
          "type": "Guid",
          "isPrimaryKey": true
        },
        {
          "name": "Email",
          "type": "Email",
          "isValueObject": true,
          "isUnique": true
        }
      ]
    }
  ]
}
```

### Step 2: Generate Code

```bash
# Install the DSL generator
npm install -g crud-dsl-generator

# Generate code
crud-dsl generate --input domain.dsl.json --output ./src --stack dotnet
```

### Step 3: Customize Templates

Templates use Liquid/Scriban syntax:

```liquid
namespace {{ namespace }}.Domain.{{ module }}
{
    public class {{ entity.name }} : AggregateRoot<{{ entity.idType }}>
    {
        {% for property in entity.properties %}
        public {{ property.type }} {{ property.name }} { get; private set; }
        {% endfor %}
        
        public static Result<{{ entity.name }}> Create({{ entity.name }}CreateDto dto)
        {
            // Business rules validation
            // Create entity
            // Raise domain events
        }
    }
}
```

---

## Best Practices

### 1. Domain Modeling
- ✅ Start with domain entities and value objects
- ✅ Define clear aggregate boundaries
- ✅ Use value objects for business concepts
- ✅ Implement domain events for state changes
- ❌ Avoid anemic domain models
- ❌ Don't expose setters on domain entities

### 2. CQRS Implementation
- ✅ Separate command and query models
- ✅ Use specific DTOs for each query
- ✅ Implement read-optimized projections
- ❌ Don't reuse command models for queries
- ❌ Avoid complex logic in query handlers

### 3. Event-Driven Design
- ✅ Use domain events for internal communication
- ✅ Implement integration events for external systems
- ✅ Consider event sourcing for audit requirements
- ❌ Don't couple services through shared databases
- ❌ Avoid synchronous communication between services

### 4. Security Considerations
- ✅ Implement authentication at API gateway
- ✅ Use policy-based authorization
- ✅ Encrypt sensitive data at rest
- ✅ Audit all data modifications
- ❌ Don't trust client-side validation
- ❌ Avoid storing sensitive data in logs

### 5. Performance Optimization
- ✅ Implement caching strategies
- ✅ Use pagination for list queries
- ✅ Optimize database queries with indexes
- ✅ Consider CQRS for read-heavy scenarios
- ❌ Don't fetch unnecessary data
- ❌ Avoid N+1 query problems

---

## Examples

### E-Commerce System

```json
{
  "entities": [
    {
      "name": "Product",
      "type": "aggregateRoot",
      "domain": "Catalog",
      "properties": [
        {"name": "Sku", "type": "string", "isUnique": true},
        {"name": "Price", "type": "Money", "isValueObject": true},
        {"name": "Stock", "type": "int"}
      ],
      "methods": [
        {
          "name": "UpdatePrice",
          "parameters": [{"name": "newPrice", "type": "Money"}],
          "businessRules": ["PriceMustBePositive"],
          "domainEvents": ["ProductPriceUpdatedEvent"]
        }
      ]
    },
    {
      "name": "Order",
      "type": "aggregateRoot",
      "domain": "Sales",
      "properties": [
        {"name": "OrderNumber", "type": "string", "isUnique": true},
        {"name": "CustomerId", "type": "Guid"},
        {"name": "Items", "type": "List<OrderItem>"},
        {"name": "Status", "type": "OrderStatus", "isEnum": true}
      ]
    }
  ]
}
```

### Banking System

```json
{
  "entities": [
    {
      "name": "Account",
      "type": "aggregateRoot",
      "domain": "Banking",
      "properties": [
        {"name": "AccountNumber", "type": "string", "isUnique": true},
        {"name": "Balance", "type": "Money", "isValueObject": true},
        {"name": "Type", "type": "AccountType", "isEnum": true}
      ],
      "methods": [
        {
          "name": "Deposit",
          "parameters": [{"name": "amount", "type": "Money"}],
          "businessRules": ["AmountMustBePositive"],
          "domainEvents": ["MoneyDepositedEvent"]
        },
        {
          "name": "Withdraw",
          "parameters": [{"name": "amount", "type": "Money"}],
          "businessRules": ["SufficientBalance", "WithdrawalLimit"],
          "domainEvents": ["MoneyWithdrawnEvent"]
        }
      ]
    }
  ]
}
```

---

## Stack Configurations

### .NET Stack

```json
{
  "stack": "dotnet",
  "version": "8.0",
  "frameworks": {
    "domain": "Clean Architecture",
    "application": "MediatR",
    "infrastructure": "Entity Framework Core",
    "api": "ASP.NET Core",
    "testing": "xUnit"
  }
}
```

### Java Stack

```json
{
  "stack": "java",
  "version": "17",
  "frameworks": {
    "domain": "DDD",
    "application": "Spring Boot",
    "infrastructure": "Spring Data JPA",
    "api": "Spring Web",
    "testing": "JUnit 5"
  }
}
```

### Node.js Stack

```json
{
  "stack": "nodejs",
  "version": "20",
  "frameworks": {
    "domain": "TypeScript",
    "application": "NestJS",
    "infrastructure": "TypeORM",
    "api": "Express/Fastify",
    "testing": "Jest"
  }
}
```

### Python Stack

```json
{
  "stack": "python",
  "version": "3.11",
  "frameworks": {
    "domain": "Domain Model",
    "application": "FastAPI",
    "infrastructure": "SQLAlchemy",
    "api": "FastAPI",
    "testing": "pytest"
  }
}
```

---

## Advanced Features

### Event Sourcing Configuration

```json
{
  "eventSourcing": {
    "enabled": true,
    "eventStore": "EventStore|Kafka|Custom",
    "snapshotStrategy": {
      "enabled": true,
      "frequency": 100
    },
    "projections": [
      {
        "name": "CustomerReadModel",
        "events": ["CustomerCreated", "CustomerUpdated"],
        "storage": "PostgreSQL"
      }
    ]
  }
}
```

### Saga Configuration

```json
{
  "sagas": [
    {
      "name": "OrderProcessingSaga",
      "triggers": ["OrderPlaced"],
      "steps": [
        {"action": "ReserveInventory", "compensate": "ReleaseInventory"},
        {"action": "ChargePayment", "compensate": "RefundPayment"},
        {"action": "ShipOrder", "compensate": "CancelShipment"}
      ]
    }
  ]
}
```

### Multi-Tenancy Configuration

```json
{
  "multiTenancy": {
    "enabled": true,
    "strategy": "Database|Schema|Table",
    "identificationStrategy": "Header|Subdomain|Claim",
    "isolation": {
      "data": true,
      "configuration": false,
      "cache": true
    }
  }
}
```

---

## Migration Guide

### From Version 1.x to 2.0

1. **Update Schema Reference**
   ```json
   // Old
   "$schema": "https://sahmie.com/schemas/dsl/v1.0.0/schema.json"
   
   // New
   "$schema": "https://crud-dsl.org/schemas/v2.0.0/schema.json"
   ```

2. **Update Stack Configuration**
   - Add explicit technology stack definition
   - Specify framework versions
   - Define package dependencies

3. **Update Entity Definitions**
   - Use new feature flags structure
   - Add explicit domain boundaries
   - Define business rules separately

---

## Troubleshooting

### Common Issues

1. **Schema Validation Errors**
   - Ensure schema version matches DSL version
   - Validate JSON syntax
   - Check required fields

2. **Code Generation Failures**
   - Verify template paths
   - Check stack configuration
   - Ensure all dependencies are defined

3. **Performance Issues**
   - Review caching configuration
   - Optimize query specifications
   - Consider CQRS for read-heavy operations

---

## Contributing

We welcome contributions! Please see our [Contributing Guide](CONTRIBUTING.md) for details.

### Development Setup

```bash
# Clone the repository
git clone https://github.com/crud-dsl/generator.git

# Install dependencies
npm install

# Run tests
npm test

# Build
npm run build
```

---

## License

This DSL is licensed under the MIT License. See [LICENSE](LICENSE) file for details.

---

## Support

- **Documentation**: https://crud-dsl.org/docs
- **Issues**: https://github.com/crud-dsl/generator/issues
- **Discussions**: https://github.com/crud-dsl/generator/discussions
- **Email**: support@crud-dsl.org

---

## Roadmap

### Version 2.1 (Q2 2024)
- GraphQL schema generation
- gRPC service definitions
- Kubernetes deployment manifests

### Version 2.2 (Q3 2024)
- AI-powered code suggestions
- Visual DSL designer
- Real-time collaboration

### Version 3.0 (Q4 2024)
- Cloud-native patterns
- Serverless support
- Low-code integration

---

## Acknowledgments

This DSL is inspired by industry best practices and architectural patterns from:
- Eric Evans' Domain-Driven Design
- Robert C. Martin's Clean Architecture
- Martin Fowler's Enterprise Application Architecture
- Microsoft's .NET Application Architecture Guides
- Vaughn Vernon's Implementing Domain-Driven Design

---

**Last Updated**: January 2024
**Version**: 2.0.0
**Status**: Production Ready