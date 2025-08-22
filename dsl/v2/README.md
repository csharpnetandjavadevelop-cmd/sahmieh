# Sahmie DSL v2.0 - Enterprise .NET Core Code Generation System

## 🚀 Overview

The Sahmie DSL (Domain Specific Language) is a comprehensive, production-ready code generation system designed for enterprise .NET Core applications. It follows Domain-Driven Design (DDD), CQRS patterns, and Clean Architecture principles to generate complete, scalable CRUD applications.

## 📋 Table of Contents

- [Features](#features)
- [Quick Start](#quick-start)
- [Architecture](#architecture)
- [DSL Structure](#dsl-structure)
- [Best Practices](#best-practices)
- [Configuration Guide](#configuration-guide)
- [Template System](#template-system)
- [Migration Strategy](#migration-strategy)
- [Security](#security)
- [Performance](#performance)
- [Troubleshooting](#troubleshooting)

## ✨ Features

### Core Capabilities
- **Clean Architecture**: Automatic generation of Domain, Application, Infrastructure, and API layers
- **DDD Support**: Aggregates, Entities, Value Objects, Domain Events, and Specifications
- **CQRS Pattern**: Separate Command and Query models with handlers
- **Event-Driven**: Domain events and integration events support
- **Multi-Database**: Support for SQL Server, PostgreSQL, MySQL, and more
- **API First**: RESTful API with OpenAPI/Swagger documentation
- **Security**: JWT authentication, RBAC, policy-based authorization
- **Resilience**: Circuit breakers, retries, timeouts, and bulkhead patterns
- **Observability**: Structured logging, distributed tracing, metrics, and health checks

### Advanced Features
- **Multi-Tenancy**: Database, schema, or table-level isolation
- **Event Sourcing**: Optional event sourcing with snapshots
- **Caching**: Multi-level caching with Redis support
- **Background Jobs**: Hangfire integration for scheduled tasks
- **Real-time**: SignalR support for WebSocket communication
- **Localization**: Multi-language support with resource management
- **Audit Trail**: Comprehensive audit logging with change tracking
- **Workflow**: Business process automation with Elsa
- **Search**: Elasticsearch integration for full-text search
- **Storage**: File storage abstraction (Local, Azure, AWS S3)

## 🚀 Quick Start

### 1. Installation

```bash
# Install the DSL CLI tool
dotnet tool install -g Sahmie.DSL.CLI

# Verify installation
sahmie-dsl --version
```

### 2. Create Your First DSL

```json
{
  "$schema": "https://sahmie.com/schemas/dsl/v2.0.0/schema.json",
  "version": "2.0.0",
  "metadata": {
    "name": "MyProject",
    "description": "My awesome project"
  },
  "configuration": {
    // Your configuration
  },
  "domains": [
    // Your domain models
  ]
}
```

### 3. Generate Code

```bash
# Validate DSL
sahmie-dsl validate my-project.dsl.json

# Generate code
sahmie-dsl generate my-project.dsl.json --output ./src

# Generate with specific features
sahmie-dsl generate my-project.dsl.json --features api,tests,docs
```

## 🏗️ Architecture

### Clean Architecture Layers

```
src/
├── Core/                      # Business Logic
│   ├── {Module}.Domain/       # Entities, Value Objects, Events
│   └── {Module}.Application/  # Use Cases, DTOs, Interfaces
├── Infrastructure/            # External Concerns
│   ├── {Module}.Infrastructure/ # Data, External Services
│   └── {Module}.Persistence/    # EF Core, Repositories
├── Presentation/              # User Interface
│   └── {Module}.Api/          # REST API Controllers
├── Shared/                    # Cross-Cutting Concerns
│   └── {Module}.Shared/       # Common utilities
└── Tests/                     # Test Projects
    ├── {Module}.UnitTests/
    └── {Module}.IntegrationTests/
```

### Supported Architecture Patterns

1. **Clean Architecture** (Default)
2. **Onion Architecture**
3. **Hexagonal Architecture**
4. **Layered Architecture**
5. **Vertical Slice Architecture**

## 📁 DSL Structure

### Root Configuration

```json
{
  "version": "2.0.0",
  "metadata": {
    "name": "ProjectName",
    "description": "Project description",
    "author": "Your Name",
    "targetFramework": "net8.0"
  },
  "global": {
    "company": "YourCompany",
    "product": "YourProduct",
    "environment": {
      "development": { /* env config */ },
      "staging": { /* env config */ },
      "production": { /* env config */ }
    }
  }
}
```

### Domain Definition

```json
{
  "domains": [
    {
      "name": "Users",
      "boundedContext": "Identity",
      "entities": [
        {
          "name": "User",
          "type": "aggregateRoot",
          "properties": [
            {
              "name": "Id",
              "type": "long",
              "isPrimaryKey": true
            },
            {
              "name": "Email",
              "type": "Email",
              "isValueObject": true,
              "isRequired": true,
              "isUnique": true
            }
          ],
          "methods": [
            {
              "name": "Create",
              "static": true,
              "returns": "Result<User>",
              "businessRules": [
                {"type": "uniqueness", "field": "Email"}
              ]
            }
          ],
          "domainEvents": [
            {
              "name": "UserCreatedEvent",
              "properties": [
                {"name": "UserId", "type": "long"},
                {"name": "Email", "type": "string"}
              ]
            }
          ]
        }
      ]
    }
  ]
}
```

### Application Layer

```json
{
  "application": {
    "commands": [
      {
        "name": "CreateUserCommand",
        "entity": "User",
        "type": "create",
        "properties": [
          {"name": "Email", "type": "string", "required": true}
        ],
        "returns": "long",
        "authorization": {
          "roles": ["Admin"],
          "policies": ["CreateUserPolicy"]
        },
        "validation": {
          "rules": [
            {"property": "Email", "type": "email"}
          ]
        }
      }
    ],
    "queries": [
      {
        "name": "GetUsersQuery",
        "entity": "User",
        "type": "list",
        "parameters": [
          {"name": "PageNumber", "type": "int", "default": 1},
          {"name": "PageSize", "type": "int", "default": 20}
        ],
        "returns": "PagedResult<UserDto>",
        "caching": {
          "enabled": true,
          "duration": 300
        }
      }
    ]
  }
}
```

### Infrastructure Configuration

```json
{
  "infrastructure": {
    "persistence": {
      "contexts": [
        {
          "name": "ApplicationDbContext",
          "database": "SqlServer",
          "configurations": [
            {
              "entity": "User",
              "table": "Users",
              "schema": "identity",
              "indexes": [
                {
                  "name": "IX_Users_Email",
                  "columns": ["Email"],
                  "isUnique": true
                }
              ]
            }
          ]
        }
      ]
    },
    "api": {
      "controllers": [
        {
          "name": "UsersController",
          "route": "api/v{version}/users",
          "endpoints": [
            {
              "method": "POST",
              "route": "",
              "command": "CreateUserCommand",
              "response": "CreatedResult<long>"
            }
          ]
        }
      ]
    }
  }
}
```

## 🎯 Best Practices

### 1. Domain Modeling

✅ **DO:**
- Use Value Objects for domain concepts without identity
- Define invariants and business rules in the domain
- Raise domain events for important state changes
- Keep aggregates small and focused

❌ **DON'T:**
- Put business logic in controllers or services
- Create anemic domain models
- Expose domain entities directly through APIs
- Share aggregates across bounded contexts

### 2. CQRS Implementation

✅ **DO:**
- Separate read and write models
- Use specific DTOs for each query
- Implement validation in command handlers
- Cache query results when appropriate

❌ **DON'T:**
- Reuse commands for different operations
- Mix queries and commands
- Return domain entities from queries
- Modify state in query handlers

### 3. API Design

✅ **DO:**
- Follow RESTful conventions
- Version your APIs
- Use proper HTTP status codes
- Implement rate limiting

❌ **DON'T:**
- Expose internal implementation details
- Use verbs in resource URLs
- Return sensitive data in responses
- Ignore CORS configuration

### 4. Security

✅ **DO:**
- Use parameterized queries
- Implement proper authentication
- Encrypt sensitive data
- Validate all inputs
- Use HTTPS everywhere

❌ **DON'T:**
- Store passwords in plain text
- Trust client-side validation
- Log sensitive information
- Use default security keys

### 5. Performance

✅ **DO:**
- Implement caching strategies
- Use async/await properly
- Optimize database queries
- Implement pagination
- Use connection pooling

❌ **DON'T:**
- Load unnecessary data
- Use synchronous I/O operations
- Ignore N+1 query problems
- Cache sensitive data

## ⚙️ Configuration Guide

### Database Configuration

```json
{
  "defaults": {
    "database": {
      "provider": "SqlServer",
      "connectionString": "${CONNECTION_STRING}",
      "maxRetryCount": 3,
      "commandTimeout": 30,
      "enableSensitiveDataLogging": false
    }
  }
}
```

### Security Configuration

```json
{
  "security": {
    "authentication": {
      "type": "JWT",
      "issuer": "https://your-domain.com",
      "audience": "https://your-domain.com",
      "expiration": 3600
    },
    "authorization": {
      "type": "RBAC",
      "enablePolicies": true
    },
    "encryption": {
      "algorithm": "AES256",
      "keyRotation": true
    }
  }
}
```

### Caching Configuration

```json
{
  "caching": {
    "enabled": true,
    "provider": "Redis",
    "defaultExpiration": 300,
    "connectionString": "${REDIS_CONNECTION}"
  }
}
```

### Logging Configuration

```json
{
  "logging": {
    "provider": "Serilog",
    "minimumLevel": "Information",
    "sinks": ["Console", "File", "Elasticsearch"],
    "outputTemplate": "[{Timestamp:HH:mm:ss} {Level:u3}] {Message:lj}{NewLine}{Exception}"
  }
}
```

## 🎨 Template System

### Template Engine Support

- **Scriban** (Default) - Fast and secure
- **Liquid** - Shopify's template engine
- **Razor** - ASP.NET Core native
- **Handlebars** - Logic-less templates

### Custom Templates

```json
{
  "templates": {
    "engine": "Scriban",
    "localPath": "./templates",
    "customization": {
      "allowOverride": true,
      "customPath": "./custom-templates",
      "priority": "custom-first"
    }
  }
}
```

### Template Categories

```
templates/
├── domain/
│   ├── aggregate-root.scriban
│   ├── entity.scriban
│   └── value-object.scriban
├── application/
│   ├── command.scriban
│   ├── query.scriban
│   └── handler.scriban
├── infrastructure/
│   ├── repository.scriban
│   └── db-context.scriban
└── api/
    └── controller.scriban
```

## 🔄 Migration Strategy

### Version Migration

```bash
# Check current version
sahmie-dsl version check my-project.dsl.json

# Migrate to new version
sahmie-dsl migrate my-project.dsl.json --to-version 2.0.0

# Backup before migration
sahmie-dsl migrate my-project.dsl.json --backup
```

### Breaking Changes

When migrating between major versions:

1. **Backup your DSL files**
2. **Review breaking changes in release notes**
3. **Run migration tool with --dry-run**
4. **Test generated code thoroughly**
5. **Update custom templates if needed**

## 🔒 Security

### Security Features

- **Authentication**: JWT, OAuth2, OpenID Connect
- **Authorization**: RBAC, ABAC, Policy-based
- **Encryption**: AES-256, RSA, Key rotation
- **Headers**: HSTS, CSP, XSS Protection
- **Audit**: Complete audit trail with tamper detection
- **PII**: Automatic PII detection and masking

### Security Checklist

- [ ] Enable HTTPS everywhere
- [ ] Implement rate limiting
- [ ] Use parameterized queries
- [ ] Encrypt sensitive data at rest
- [ ] Implement proper CORS policies
- [ ] Regular security updates
- [ ] Security headers configured
- [ ] Input validation on all endpoints
- [ ] Output encoding for XSS prevention
- [ ] SQL injection prevention

## ⚡ Performance

### Performance Optimizations

1. **Database**
   - Connection pooling
   - Query optimization
   - Proper indexing
   - Batch operations
   - Async operations

2. **Caching**
   - Response caching
   - Distributed caching
   - Memory caching
   - Cache invalidation

3. **API**
   - Response compression
   - Pagination
   - Field filtering
   - ETag support

4. **Code Generation**
   - Minimal allocations
   - Struct usage where appropriate
   - Span<T> and Memory<T>
   - Object pooling

## 🐛 Troubleshooting

### Common Issues

#### 1. Schema Validation Errors

```bash
# Validate with detailed output
sahmie-dsl validate my-project.dsl.json --verbose

# Check specific section
sahmie-dsl validate my-project.dsl.json --section domains
```

#### 2. Generation Failures

```bash
# Generate with debug logging
sahmie-dsl generate my-project.dsl.json --log-level Debug

# Generate specific module only
sahmie-dsl generate my-project.dsl.json --module Users
```

#### 3. Template Errors

```bash
# Test template rendering
sahmie-dsl template test --template domain/entity --data sample.json

# Validate all templates
sahmie-dsl template validate --path ./templates
```

### Getting Help

- **Documentation**: https://docs.sahmie.com/dsl
- **GitHub Issues**: https://github.com/sahmie/dsl/issues
- **Stack Overflow**: Tag with `sahmie-dsl`
- **Discord**: https://discord.gg/sahmie

## 📚 Examples

### Complete Example Projects

1. **E-Commerce System**: Multi-tenant SaaS platform
2. **Healthcare Management**: HIPAA-compliant system
3. **Financial Services**: High-performance trading platform
4. **IoT Platform**: Real-time device management

Find examples at: https://github.com/sahmie/dsl-examples

## 🤝 Contributing

We welcome contributions! Please see our [Contributing Guide](CONTRIBUTING.md) for details.

## 📄 License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## 🙏 Acknowledgments

- Domain-Driven Design by Eric Evans
- Clean Architecture by Robert C. Martin
- Microsoft .NET Team
- Open source community

---

**Built with ❤️ by the Sahmie Team**