# CycleStore Knowledge Transfer Guide

## Purpose

This guide provides a structured approach for transferring knowledge about the CycleStore Clean Architecture application to new team members, stakeholders, and operations personnel.

## Table of Contents

1. [Audience-Specific Training Paths](#audience-specific-training-paths)
2. [Week 1: Orientation](#week-1-orientation)
3. [Week 2: Architecture Deep Dive](#week-2-architecture-deep-dive)
4. [Week 3: Hands-On Development](#week-3-hands-on-development)
5. [Week 4: Production Operations](#week-4-production-operations)
6. [Reference Materials](#reference-materials)
7. [Knowledge Assessment](#knowledge-assessment)

## Audience-Specific Training Paths

### For New Developers

**Prerequisites**:
- C# and .NET experience
- Basic understanding of web development
- Familiarity with SQL Server

**Training Path** (3-4 weeks):
1. Week 1: Architecture fundamentals
2. Week 2: Domain and Application layers
3. Week 3: Infrastructure and Presentation layers
4. Week 4: Development workflow and best practices

### For Operations/DevOps Engineers

**Prerequisites**:
- Understanding of CI/CD concepts
- Docker and container orchestration knowledge
- Database administration basics

**Training Path** (2 weeks):
1. Week 1: Infrastructure and deployment
2. Week 2: Monitoring, troubleshooting, and maintenance

### For QA Engineers

**Prerequisites**:
- Testing methodologies
- API testing experience

**Training Path** (2 weeks):
1. Week 1: Application architecture and API
2. Week 2: Testing strategies and automation

### For Database Administrators

**Prerequisites**:
- SQL Server administration
- Database design principles

**Training Path** (1 week):
1. Database schema and migrations
2. Performance tuning and maintenance

---

## Week 1: Orientation

### Day 1: Project Overview

**Morning Session (2 hours)**

**Topics**:
- Project history and migration journey
- Business domain (e-commerce for cycling products)
- Key stakeholders and team structure

**Activities**:
1. Read `README.md` (30 min)
2. Review `MIGRATION_PROGRESS.md` (30 min)
3. Watch architecture overview presentation (45 min)
4. Q&A session (15 min)

**Deliverables**:
- Understanding of project goals
- Familiarity with business domain

---

**Afternoon Session (2 hours)**

**Topics**:
- Development environment setup
- First successful build and run

**Activities**:
1. Clone repository
2. Install prerequisites (.NET 8 SDK, SQL Server, Docker)
3. Configure database connection
4. Build solution: `dotnet build CycleStore.sln`
5. Run application: `dotnet run --project CycleStore.Web`
6. Access Swagger UI: `https://localhost:5001/swagger`
7. Explore running application

**Deliverables**:
- Working development environment
- Application running locally

---

### Day 2: Clean Architecture Fundamentals

**Morning Session (2 hours)**

**Topics**:
- What is Clean Architecture?
- Layer responsibilities and dependencies
- Dependency Rule explained

**Reading Materials**:
- `ARCHITECTURE.md` sections 1-3
- `docs/adr/001-clean-architecture.md`

**Activities**:
1. Study architecture diagram
2. Explore project structure in IDE
3. Identify which layer each project belongs to
4. Trace a request from API to database

**Exercise**:
Draw the dependency flow for: `GET /api/v1/products/1`
```
HTTP Request → ProductsController → MediatR →
GetProductByIdQueryHandler → IProductRepository →
ProductRepository → DbContext → SQL Server
```

---

**Afternoon Session (2 hours)**

**Topics**:
- Domain layer deep dive
- Entities vs Value Objects
- Domain events

**Activities**:
1. Explore `CycleStore.Domain` project
2. Read `Product.cs` entity
3. Study `Price.cs` value object
4. Understand domain interfaces

**Exercise**:
- Identify all entities in the domain
- Identify all value objects
- Explain the difference between them

**Deliverables**:
- Understanding of Clean Architecture principles
- Familiarity with Domain layer

---

### Day 3: CQRS Pattern

**Morning Session (2 hours)**

**Topics**:
- What is CQRS?
- Commands vs Queries
- MediatR library usage

**Reading Materials**:
- `docs/adr/002-cqrs-pattern.md`
- MediatR documentation

**Activities**:
1. Study `GetProductByIdQuery` and its handler
2. Study `CreateProductCommand` and its handler
3. Understand pipeline behaviors (validation, logging)

**Practical Exercise**:
Create a new query: `GetProductsByColorQuery`
```csharp
// 1. Create query class
public class GetProductsByColorQuery : IRequest<List<ProductDto>>
{
    public string Color { get; set; }
}

// 2. Create handler
public class GetProductsByColorQueryHandler : IRequestHandler<...>
{
    // Implementation
}

// 3. Register in controller
[HttpGet("by-color/{color}")]
public async Task<ActionResult> GetByColor(string color)
{
    var query = new GetProductsByColorQuery { Color = color };
    var result = await _mediator.Send(query);
    return Ok(result);
}
```

---

**Afternoon Session (2 hours)**

**Topics**:
- Repository pattern
- Entity Framework Core basics
- Database context

**Reading Materials**:
- `docs/adr/003-database-strategy.md`
- `DATABASE.md`

**Activities**:
1. Explore `IProductRepository` interface
2. Study `ProductRepository` implementation
3. Understand `CycleStoreDbContext`
4. Review entity configurations

---

### Day 4: API and Testing

**Morning Session (2 hours)**

**Topics**:
- RESTful API design
- API versioning
- Request/response patterns

**Reading Materials**:
- `API.md`
- Swagger documentation

**Activities**:
1. Explore `ProductsController`
2. Test API endpoints with Swagger UI
3. Understand `ApiResponse<T>` wrapper
4. Study error handling

**Exercise**:
Use Postman or cURL to:
- Get all products (paginated)
- Get a single product
- Search products by name
- Handle 404 errors

---

**Afternoon Session (2 hours)**

**Topics**:
- Testing strategy
- Unit tests
- Integration tests

**Reading Materials**:
- `TESTING.md`

**Activities**:
1. Explore test projects
2. Run tests: `./run-tests.sh`
3. Study example unit tests
4. Study example integration tests

**Exercise**:
Write a unit test for `GetProductByIdQueryHandler`:
```csharp
[Fact]
public async Task Handle_ProductExists_ReturnsDto()
{
    // Arrange
    var mockRepo = new Mock<IProductRepository>();
    mockRepo.Setup(r => r.GetByIdAsync(1))
            .ReturnsAsync(new Product { ProductId = 1, Name = "Test" });

    // Act & Assert
}
```

---

### Day 5: Review and Hands-On

**Morning Session (2 hours)**

**Review**:
- Clean Architecture principles
- CQRS pattern
- Repository pattern
- API design

**Q&A Session**:
- Clarify any confusion
- Discuss real-world scenarios

---

**Afternoon Session (2 hours)**

**Hands-On Exercise**:
Implement a complete feature:
1. Add `IsOrganic` property to `Product` entity
2. Create database migration
3. Create query to filter organic products
4. Add API endpoint
5. Write tests

**Mentor Review**:
- Code review with senior developer
- Feedback and guidance

---

## Week 2: Architecture Deep Dive

### Day 1: Domain-Driven Design

**Topics**:
- Aggregates and Aggregate Roots
- Domain events
- Domain services vs Application services

**Activities**:
- Study `Product` aggregate
- Implement a domain event
- Create a domain service

---

### Day 2: Advanced CQRS

**Topics**:
- Complex queries with specifications
- Command validation with FluentValidation
- Pipeline behaviors

**Exercises**:
- Create a specification for active products
- Add validation to a command
- Implement a logging pipeline behavior

---

### Day 3: Infrastructure Services

**Topics**:
- Caching strategies
- Logging with Serilog
- External service integration

**Activities**:
- Implement caching for product queries
- Add structured logging to a handler
- Explore monitoring and metrics

---

### Day 4: Security

**Topics**:
- Authentication (JWT, API Key)
- Authorization (roles, policies)
- Security best practices

**Reading**:
- `SECURITY.md`

**Activities**:
- Understand JWT token generation
- Implement role-based authorization
- Review security headers

---

### Day 5: Performance Optimization

**Topics**:
- Database query optimization
- Caching strategies
- Async/await best practices

**Reading**:
- `PERFORMANCE.md`

**Activities**:
- Analyze slow queries
- Implement response caching
- Profile application performance

---

## Week 3: Hands-On Development

### Day 1-2: Feature Development

**Project**: Implement product reviews feature

**Requirements**:
1. Add `ProductReview` entity
2. Create database migration
3. Implement CQRS commands/queries:
   - `AddReviewCommand`
   - `GetProductReviewsQuery`
4. Add API endpoints
5. Write comprehensive tests

---

### Day 3: Code Review and Refactoring

**Activities**:
- Submit pull request
- Receive code review feedback
- Refactor based on feedback
- Understand PR process

---

### Day 4: Debugging and Troubleshooting

**Topics**:
- Using debugger effectively
- Reading logs
- Common issues and solutions

**Reading**:
- `TROUBLESHOOTING.md`

**Exercises**:
- Debug a failing test
- Investigate a slow API endpoint
- Fix a database connection issue

---

### Day 5: Best Practices

**Topics**:
- Coding standards
- Git workflow
- PR guidelines

**Reading**:
- `CONTRIBUTING.md`
- Code style guide

---

## Week 4: Production Operations

### Day 1: Deployment

**Topics**:
- Docker containerization
- CI/CD pipelines
- Environment configuration

**Reading**:
- `DEPLOYMENT.md`
- `CICD.md`

**Activities**:
- Build Docker image
- Run with docker-compose
- Explore GitHub Actions workflows

---

### Day 2: Database Management

**Topics**:
- Migration strategies
- Backup and restore
- Performance tuning

**Reading**:
- `DATABASE.md`

**Activities**:
- Create a new migration
- Apply migration to production
- Perform database backup

---

### Day 3: Monitoring and Observability

**Topics**:
- Health checks
- Application metrics
- Log aggregation

**Activities**:
- Configure health check endpoints
- Set up metrics collection
- Query application logs

---

### Day 4: Incident Response

**Topics**:
- Production issues
- Rollback procedures
- Post-mortem process

**Simulation**:
- Handle a production incident
- Perform rollback
- Write post-mortem report

---

### Day 5: Certification and Wrap-Up

**Knowledge Assessment**:
- Written exam (multiple choice + short answer)
- Practical coding exercise
- Architecture design discussion

**Certification**:
- Receive certification of completion
- Feedback on performance
- Next steps and continuing education

---

## Reference Materials

### Essential Reading

| Document | Priority | Estimated Time |
|----------|----------|----------------|
| README.md | ⭐⭐⭐ | 30 min |
| ARCHITECTURE.md | ⭐⭐⭐ | 1 hour |
| API.md | ⭐⭐⭐ | 45 min |
| DATABASE.md | ⭐⭐ | 30 min |
| TESTING.md | ⭐⭐ | 30 min |
| DEPLOYMENT.md | ⭐⭐ | 45 min |
| TROUBLESHOOTING.md | ⭐ | As needed |

### External Resources

**Clean Architecture**:
- [Clean Architecture Blog Post](https://blog.cleancoder.com/uncle-bob/2012/08/13/the-clean-architecture.html) by Uncle Bob
- [Clean Architecture Book](https://www.amazon.com/Clean-Architecture-Craftsmans-Software-Structure/dp/0134494164)

**CQRS**:
- [CQRS Pattern](https://martinfowler.com/bliki/CQRS.html) by Martin Fowler
- [MediatR GitHub](https://github.com/jbogard/MediatR)

**Entity Framework Core**:
- [EF Core Documentation](https://docs.microsoft.com/en-us/ef/core/)

**ASP.NET Core**:
- [ASP.NET Core Documentation](https://docs.microsoft.com/en-us/aspnet/core/)

---

## Knowledge Assessment

### Week 1 Assessment

**Multiple Choice (10 questions)**:
1. What is the Dependency Rule in Clean Architecture?
2. What is the difference between a Command and a Query?
3. Which layer contains entities and business rules?

**Short Answer (5 questions)**:
1. Explain the Repository pattern and its benefits
2. Describe the flow of a GET request through the application
3. What is a Value Object? Give an example.

**Practical Exercise**:
- Create a simple query and handler
- Add a new API endpoint

---

### Week 2-3 Assessment

**Architecture Design**:
- Design a new feature (e.g., shopping cart)
- Identify entities, value objects, repositories needed
- Design the API endpoints
- Outline the database schema

**Code Review**:
- Review provided code
- Identify issues
- Suggest improvements

---

### Week 4 Assessment (Operations)

**Deployment Scenario**:
- Given a deployment checklist, perform a mock deployment
- Handle a simulated production issue
- Perform rollback

**Database Management**:
- Create and apply a migration
- Optimize a slow query
- Perform backup and restore

---

## Mentorship Program

### Mentor Assignments

Each new team member is assigned:
- **Primary Mentor**: Senior developer for day-to-day questions
- **Architecture Mentor**: Lead architect for architecture questions
- **DevOps Mentor**: DevOps engineer for deployment questions

### Weekly 1-on-1s

- 30-minute sessions
- Discuss progress and challenges
- Answer questions
- Provide guidance

### Code Review Buddies

- Pair with experienced developer
- Collaborative code reviews
- Knowledge sharing

---

## Continuous Learning

### Monthly Tech Talks

- Architecture discussions
- New technology introductions
- Case studies

### Documentation Days

- Quarterly documentation review
- Update outdated content
- Add new learnings

### Innovation Time

- 10% time for learning and experimentation
- Explore new patterns and technologies
- Share findings with team

---

## Success Criteria

A team member is considered fully onboarded when they can:

✅ Independently implement new features following Clean Architecture
✅ Write comprehensive tests for their code
✅ Participate effectively in code reviews
✅ Troubleshoot common issues
✅ Deploy to staging environment
✅ Understand and explain architecture decisions

---

## Feedback Loop

### After Week 1

- Survey: Rate training materials (1-5)
- What worked well?
- What needs improvement?

### After Week 2-3

- Practical assessment feedback
- Mentor feedback
- Self-assessment

### After Week 4

- Final certification
- Comprehensive feedback
- Suggestions for improving training

---

## Contact and Support

### Questions and Support

- **Slack Channel**: #cyclestore-dev
- **Email**: dev-team@cyclestore.com
- **Office Hours**: Tuesday/Thursday 2-3 PM

### Escalation Path

1. Ask team members
2. Consult documentation
3. Ask assigned mentor
4. Escalate to lead architect
5. Post in team channel

---

**Document Version**: 1.0
**Last Updated**: February 2026
**Maintained By**: Training Team
