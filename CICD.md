# CI/CD Pipeline Documentation

## Overview

This document describes the Continuous Integration and Continuous Deployment (CI/CD) pipeline architecture for the CycleStore application. The pipeline is built using GitHub Actions and automates building, testing, security scanning, containerization, and deployment to Azure.

## Table of Contents

- [Pipeline Architecture](#pipeline-architecture)
- [Continuous Integration (CI)](#continuous-integration-ci)
- [Continuous Deployment (CD)](#continuous-deployment-cd)
- [Infrastructure as Code](#infrastructure-as-code)
- [Docker Containerization](#docker-containerization)
- [Environment Configuration](#environment-configuration)
- [Security and Compliance](#security-and-compliance)
- [Monitoring and Alerting](#monitoring-and-alerting)
- [Rollback Procedures](#rollback-procedures)
- [Feature Flags](#feature-flags)
- [Troubleshooting](#troubleshooting)

---

## Pipeline Architecture

### High-Level Flow

```
┌─────────────┐
│  Developer  │
│   Commits   │
└──────┬──────┘
       │
       ▼
┌─────────────────────────────────────────────────────────┐
│               Continuous Integration (CI)                │
│  ┌──────────┐  ┌──────────┐  ┌──────────┐  ┌─────────┐ │
│  │  Build   │→ │   Test   │→ │ Security │→ │ Docker  │ │
│  │  & Code  │  │ Coverage │  │   Scan   │  │  Build  │ │
│  │ Analysis │  │          │  │          │  │         │ │
│  └──────────┘  └──────────┘  └──────────┘  └─────────┘ │
└────────────────────┬────────────────────────────────────┘
                     │
                     ▼
┌─────────────────────────────────────────────────────────┐
│          Continuous Deployment (CD)                      │
│  ┌────────────┐  ┌───────────┐  ┌────────────────┐     │
│  │ Development│→ │  Staging  │→ │   Production   │     │
│  │   Deploy   │  │  Deploy   │  │     Deploy     │     │
│  │  (Auto)    │  │ (Auto)    │  │  (Approval)    │     │
│  └────────────┘  └───────────┘  └────────────────┘     │
└─────────────────────────────────────────────────────────┘
```

### Pipeline Components

1. **CI Pipeline** (`.github/workflows/ci.yml`)
   - Build and compile
   - Unit and integration tests
   - Code coverage reporting
   - Static code analysis
   - Security scanning
   - Docker image building

2. **CD Pipeline** (`.github/workflows/cd.yml`)
   - Environment determination
   - Database migrations
   - Blue-green deployments
   - Smoke tests
   - Automatic rollback

3. **Test Pipeline** (`.github/workflows/tests.yml`)
   - Dedicated test execution
   - Detailed test reporting
   - Coverage tracking

---

## Continuous Integration (CI)

### Build and Test Job

The CI pipeline runs on every push and pull request to `main`, `develop`, and feature branches.

#### Steps

1. **Checkout Code**
   - Shallow clones disabled for better analysis
   - Full git history available

2. **Setup .NET SDK**
   - Version: .NET 8.0
   - Cached for faster builds

3. **Restore Dependencies**
   - NuGet package restoration
   - Cached based on project file hashes

4. **Build Solution**
   ```bash
   dotnet build --configuration Release --no-restore
   ```

5. **Run Unit Tests**
   - Filter: `Category!=Integration`
   - Code coverage collection enabled
   - Results output as TRX format

6. **Run Integration Tests**
   - Uses SQL Server service container
   - Filter: `Category=Integration`
   - Connection string configured via environment

7. **Code Coverage**
   - Minimum threshold: **80%**
   - Reports merged from all test projects
   - Results uploaded to Codecov
   - PR comments with coverage summary

### Code Analysis Job

Runs static analysis tools to maintain code quality.

#### Tools

1. **SonarCloud**
   - Quality gate enforcement
   - Code smells detection
   - Technical debt tracking
   - Security vulnerability detection

2. **Roslyn Analyzers**
   - Built-in .NET analyzers
   - Latest analysis level
   - Configured via `.editorconfig`

#### Configuration

```yaml
- name: Build and analyze with SonarCloud
  env:
    SONAR_TOKEN: ${{ secrets.SONAR_TOKEN }}
  run: |
    dotnet sonarscanner begin /k:"cyclestore" /o:"your-org" /d:sonar.token="${{ secrets.SONAR_TOKEN }}"
    dotnet build
    dotnet sonarscanner end
```

### Security Scanning Job

Comprehensive security analysis of code and dependencies.

#### Security Tools

1. **OWASP Dependency Check**
   - Identifies known vulnerabilities in dependencies
   - Fails build on CVSS score ≥ 7
   - SARIF report uploaded to GitHub Security

2. **CodeQL Analysis**
   - GitHub's semantic code analysis
   - Detects security vulnerabilities
   - Supports C# language

3. **Trivy Scanner**
   - File system vulnerability scanning
   - Container image scanning
   - SARIF results integration

4. **Security Code Scan**
   - .NET specific security analyzer
   - OWASP Top 10 detection
   - SQL injection and XSS detection

### Docker Build Job

Builds and pushes Docker images to GitHub Container Registry.

#### Process

1. **Multi-stage Dockerfile**
   - Build stage with SDK
   - Publish stage for optimization
   - Runtime stage with minimal image

2. **Image Tagging Strategy**
   - Branch name
   - Pull request number
   - Semantic version
   - Git SHA
   - `latest` for main branch

3. **Registry**
   - GitHub Container Registry (ghcr.io)
   - Automatic authentication with GitHub token

4. **Security Scanning**
   - Trivy scan on built images
   - Vulnerability reporting

---

## Continuous Deployment (CD)

### Environment Strategy

Three environments with different deployment triggers:

| Environment | Trigger | Auto-Deploy | Approval Required |
|------------|---------|-------------|-------------------|
| Development | `develop` branch | Yes | No |
| Staging | `release/*` branches | Yes | No |
| Production | `main` branch | Yes | Yes (GitHub Environment) |

### Deployment Process

#### 1. Development Deployment

**Target**: Development environment in Azure
**URL**: `https://cyclestore-dev.azurewebsites.net`

```yaml
deploy-development:
  environment:
    name: development
    url: https://cyclestore-dev.azurewebsites.net
```

**Steps**:
1. Login to Azure
2. Run database migrations
3. Deploy to development slot
4. Run smoke tests
5. Notify on completion

#### 2. Staging Deployment

**Target**: Staging environment with blue-green deployment
**URL**: `https://cyclestore-staging.azurewebsites.net`

**Blue-Green Process**:
1. Create/update blue slot
2. Deploy application to blue slot
3. Run smoke tests on blue slot
4. Swap blue → staging (green)
5. Verify swap successful
6. Rollback if health checks fail

```yaml
- name: Blue-Green Swap
  run: |
    az webapp deployment slot swap \
      --resource-group cyclestore-rg \
      --name cyclestore-app \
      --slot staging-blue \
      --target-slot staging
```

#### 3. Production Deployment

**Target**: Production environment with comprehensive checks
**URL**: `https://cyclestore.azurewebsites.net`

**Process**:
1. **Approval Gate** - Manual approval required
2. **Database Backup** - Automatic backup before migration
3. **Blue Deployment** - Deploy to blue slot
4. **Comprehensive Smoke Tests**:
   - Health endpoints
   - Readiness checks
   - Liveness checks
   - Critical API endpoints
5. **Blue-Green Swap** - Switch traffic to new version
6. **Health Monitoring** - 2-minute observation period
7. **Automatic Rollback** - If any check fails

### Database Migrations

Database migrations are executed automatically as part of deployment:

```bash
dotnet ef database update \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web \
  --connection "${{ secrets.DB_CONNECTION_STRING }}"
```

**Best Practices**:
- Migrations are additive (no breaking changes)
- Production database backed up before migration
- Rollback scripts available for critical migrations
- Test migrations in staging first

### Smoke Tests

Automated health checks after deployment:

```bash
# Health check
curl -f https://app-url/health || exit 1

# Readiness check
curl -f https://app-url/health/ready || exit 1

# Liveness check
curl -f https://app-url/health/live || exit 1
```

### Post-Deployment Validation

After successful deployment:

1. **Synthetic Monitoring Tests**
   - Home page load
   - API endpoint checks
   - Critical user flows

2. **Performance Baseline**
   - Response time verification
   - Alert if > 3 seconds

3. **Application Insights Logging**
   - Deployment event tracking
   - Version tagging

---

## Infrastructure as Code

### Terraform Configuration

Located in `infrastructure/terraform/`, the IaC defines all Azure resources.

#### Resources Provisioned

1. **Resource Group**
   - Logical container for all resources
   - Environment-specific naming

2. **App Service Plan**
   - Linux-based hosting
   - Scalable SKU configuration
   - Auto-scaling rules (production)

3. **App Service**
   - .NET 8.0 runtime
   - Managed identity enabled
   - Health check configuration
   - Application settings from Key Vault

4. **Deployment Slots**
   - Blue and green slots
   - Configuration cloning
   - Traffic routing capability

5. **SQL Server & Database**
   - Azure SQL Database
   - Automated backups
   - Point-in-time restore
   - Azure AD authentication

6. **Redis Cache**
   - Distributed caching
   - TLS encryption
   - High availability (production)

7. **Application Insights**
   - Performance monitoring
   - Exception tracking
   - Custom telemetry

8. **Key Vault**
   - Secret management
   - Managed identity access
   - Network restrictions

9. **Storage Account**
   - Database backups
   - Blob versioning
   - Geo-redundant (production)

10. **Log Analytics Workspace**
    - Centralized logging
    - Query and analysis
    - Long-term retention

11. **Alerts and Monitoring**
    - CPU/Memory alerts
    - HTTP error alerts
    - Action groups for notifications

#### Usage

```bash
# Initialize Terraform
cd infrastructure/terraform
terraform init

# Plan changes
terraform plan -var-file="production.tfvars"

# Apply infrastructure
terraform apply -var-file="production.tfvars"

# Destroy (use with caution)
terraform destroy -var-file="production.tfvars"
```

#### Environment Files

Create environment-specific variable files:

- `development.tfvars`
- `staging.tfvars`
- `production.tfvars`

Example:
```hcl
environment = "production"
app_service_sku = "P1v3"
sql_database_sku = "S3"
redis_sku = "Premium"
```

---

## Docker Containerization

### Multi-Stage Dockerfile

```dockerfile
# Stage 1: Build
FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build

# Stage 2: Publish
FROM build AS publish

# Stage 3: Runtime
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS runtime
```

### Benefits

- **Smaller Image Size**: Runtime image ~200MB
- **Security**: Non-root user execution
- **Consistency**: Same image across environments
- **Fast Startup**: Optimized for cloud deployment

### Local Development with Docker Compose

The `docker-compose.yml` provides a complete local environment:

```bash
# Start all services
docker-compose up -d

# Start with monitoring stack
docker-compose --profile monitoring up -d

# Stop all services
docker-compose down

# View logs
docker-compose logs -f cyclestore-web
```

#### Services Included

- **SQL Server 2022**: Database
- **Redis**: Caching layer
- **Seq**: Structured logging
- **CycleStore.Web**: Main application
- **Prometheus** (optional): Metrics collection
- **Grafana** (optional): Dashboards

#### Access URLs

- Application: http://localhost:5000
- Seq: http://localhost:5341
- Prometheus: http://localhost:9090
- Grafana: http://localhost:3000

---

## Environment Configuration

### GitHub Secrets

Required secrets for CI/CD:

#### CI Pipeline
- `CODECOV_TOKEN`: Codecov integration
- `SONAR_TOKEN`: SonarCloud authentication

#### CD Pipeline - Development
- `AZURE_CREDENTIALS_DEV`: Azure service principal
- `DB_CONNECTION_STRING_DEV`: Database connection

#### CD Pipeline - Staging
- `AZURE_CREDENTIALS_STAGING`: Azure service principal
- `DB_CONNECTION_STRING_STAGING`: Database connection

#### CD Pipeline - Production
- `AZURE_CREDENTIALS_PROD`: Azure service principal
- `DB_CONNECTION_STRING_PROD`: Database connection
- `SQL_ADMIN_USER`: SQL Server admin username
- `SQL_ADMIN_PASSWORD`: SQL Server admin password
- `STORAGE_ACCOUNT_KEY`: Backup storage key
- `SLACK_WEBHOOK`: Notification webhook

### Azure Service Principal Creation

```bash
# Create service principal
az ad sp create-for-rbac \
  --name "cyclestore-github-actions" \
  --role contributor \
  --scopes /subscriptions/{subscription-id}/resourceGroups/{resource-group} \
  --sdk-auth

# Output (save as AZURE_CREDENTIALS secret)
{
  "clientId": "<GUID>",
  "clientSecret": "<SECRET>",
  "subscriptionId": "<GUID>",
  "tenantId": "<GUID>",
  ...
}
```

### Environment Protection Rules

Configure in GitHub repository settings:

**Production Environment**:
- Required reviewers: 2 team members
- Wait timer: 10 minutes
- Deployment branches: `main` only

---

## Security and Compliance

### Security Scanning

#### Dependency Vulnerabilities
- **OWASP Dependency Check**: NuGet packages
- **Trivy**: Container images and file systems
- **GitHub Dependabot**: Automated updates

#### Static Application Security Testing (SAST)
- **CodeQL**: Semantic code analysis
- **Security Code Scan**: .NET specific
- **SonarCloud**: Security hotspots

#### Results Integration
- SARIF reports uploaded to GitHub Security
- Alerts visible in Security tab
- PR checks block on high severity

### Compliance

- **Code Coverage**: Minimum 80%
- **Security Threshold**: CVSS < 7
- **Quality Gate**: SonarCloud checks pass
- **Test Results**: All tests must pass

---

## Monitoring and Alerting

### Application Insights

Automatic tracking of:
- Request/response times
- Failed requests
- Dependencies
- Exceptions
- Custom events

### Azure Monitor Alerts

Configured via Terraform:

1. **CPU Alert**: Triggers when CPU > 80%
2. **Memory Alert**: Triggers when memory > 80%
3. **HTTP Errors**: Triggers when 5xx errors > 10

### Log Analytics

- Centralized log storage
- KQL query capability
- 90-day retention (production)
- 30-day retention (dev/staging)

### Notification Channels

- Email notifications
- Slack webhooks (production)
- Azure Monitor action groups

---

## Rollback Procedures

### Automatic Rollback

The CD pipeline automatically rolls back on:
- Failed smoke tests
- Health check failures
- Deployment errors

```yaml
- name: Rollback on Failure
  if: failure()
  run: |
    az webapp deployment slot swap \
      --slot blue \
      --target-slot production
```

### Manual Rollback

#### Option 1: Slot Swap via Azure Portal
1. Navigate to App Service
2. Go to Deployment slots
3. Click "Swap"
4. Select source and target slots
5. Confirm swap

#### Option 2: Azure CLI
```bash
# Swap slots
az webapp deployment slot swap \
  --resource-group cyclestore-prod-rg \
  --name cyclestore-app \
  --slot blue \
  --target-slot production

# Restart app
az webapp restart \
  --resource-group cyclestore-prod-rg \
  --name cyclestore-app
```

#### Option 3: Git Tag Rollback
```bash
# Find previous release tag
git tag -l "release-*"

# Revert to previous release
git revert <commit-hash>

# Push to trigger deployment
git push origin main
```

### Database Rollback

For migrations requiring rollback:

```bash
# List migrations
dotnet ef migrations list

# Rollback to specific migration
dotnet ef database update <migration-name> \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web

# Or restore from backup
az sql db restore \
  --resource-group cyclestore-prod-rg \
  --server cyclestore-sql-server \
  --name CycleStoreDB \
  --dest-name CycleStoreDB \
  --time "2024-01-01T12:00:00Z"
```

---

## Feature Flags

### Configuration

Feature flags are managed via `appsettings.FeatureFlags.json` and Azure App Configuration.

```json
{
  "FeatureManagement": {
    "UseRedisCache": true,
    "NewProductCatalog": false,
    "EnhancedCheckoutFlow": false
  }
}
```

### Gradual Rollouts

#### Percentage-Based Rollout
```json
{
  "NewProductCatalog": {
    "EnabledFor": [
      {
        "Name": "Percentage",
        "Parameters": { "Value": 25 }
      }
    ]
  }
}
```

#### Time Window Rollout
```json
{
  "EnhancedCheckoutFlow": {
    "EnabledFor": [
      {
        "Name": "TimeWindow",
        "Parameters": {
          "Start": "2024-06-01T00:00:00Z",
          "End": "2024-12-31T23:59:59Z"
        }
      }
    ]
  }
}
```

#### User Targeting
```json
{
  "BetaFeatures": {
    "EnabledFor": [
      {
        "Name": "Targeting",
        "Parameters": {
          "Audience": {
            "Users": ["beta-tester@example.com"],
            "Groups": ["beta-testers"],
            "DefaultRolloutPercentage": 10
          }
        }
      }
    ]
  }
}
```

### Feature Flag Management

Update feature flags without redeployment:

```bash
# Via Azure App Configuration
az appconfig kv set \
  --name cyclestore-config \
  --key "FeatureManagement:NewProductCatalog" \
  --value "true"
```

---

## Troubleshooting

### Common Issues

#### Build Failures

**Problem**: NuGet restore fails
```bash
error NU1101: Unable to find package
```

**Solution**:
- Clear NuGet cache: `dotnet nuget locals all --clear`
- Check NuGet.config sources
- Verify package version exists

#### Test Failures

**Problem**: Integration tests fail in CI
```bash
Could not connect to SQL Server
```

**Solution**:
- Verify SQL Server service container is healthy
- Check connection string environment variable
- Ensure firewall rules allow connections

#### Deployment Failures

**Problem**: Azure deployment times out
```bash
Error: The deployment operation timed out
```

**Solution**:
- Check App Service logs in Azure Portal
- Verify application starts successfully
- Review Application Insights for startup errors
- Check Key Vault access permissions

#### Health Check Failures

**Problem**: Smoke tests fail after deployment
```bash
curl: (22) The requested URL returned error: 503
```

**Solution**:
- Allow more warm-up time
- Check application logs
- Verify database connectivity
- Check Redis cache availability

### Debugging Pipeline

#### View Logs
```bash
# GitHub Actions logs
# Navigate to: Actions tab → Select workflow run → View logs

# Azure App Service logs
az webapp log tail \
  --resource-group cyclestore-prod-rg \
  --name cyclestore-app
```

#### Test Locally
```bash
# Run same commands as CI
dotnet restore
dotnet build --configuration Release
dotnet test --no-build

# Test Docker build
docker build -t cyclestore-test .
docker run -p 8080:8080 cyclestore-test
```

### Support Contacts

- **Pipeline Issues**: DevOps Team (devops@example.com)
- **Infrastructure**: Cloud Team (cloud@example.com)
- **Security Concerns**: Security Team (security@example.com)

---

## Best Practices

### Git Workflow

1. Create feature branch from `develop`
2. Make changes and commit
3. Push and create pull request
4. CI runs automatically
5. Request code review
6. Merge to `develop` after approval
7. CI/CD deploys to development
8. Create release branch for staging
9. Merge to `main` for production

### Deployment Schedule

- **Development**: Continuous (every commit)
- **Staging**: Daily (end of day)
- **Production**: Weekly (Tuesdays, 10 AM EST)

### Change Management

1. All production deployments require:
   - Approved pull request
   - Passing CI checks
   - Code review by 2+ developers
   - QA sign-off in staging
   - Deployment window approval

2. Emergency hotfixes:
   - Create `hotfix/*` branch from `main`
   - Fast-track approval process
   - Deploy to production after testing
   - Merge back to `develop` and `main`

### Secrets Management

- Never commit secrets to Git
- Use Azure Key Vault for runtime secrets
- Use GitHub Secrets for pipeline secrets
- Rotate secrets every 90 days
- Audit secret access regularly

---

## Maintenance

### Pipeline Updates

Keep pipeline dependencies updated:

```yaml
# Update GitHub Actions versions
uses: actions/checkout@v4  # Check for v5
uses: actions/setup-dotnet@v4  # Check for updates
```

### Infrastructure Updates

```bash
# Update Terraform providers
cd infrastructure/terraform
terraform init -upgrade

# Review changes
terraform plan

# Apply updates
terraform apply
```

### Container Base Images

```dockerfile
# Keep base images updated
FROM mcr.microsoft.com/dotnet/sdk:8.0  # Monitor for security updates
FROM mcr.microsoft.com/dotnet/aspnet:8.0
```

---

## Additional Resources

- [GitHub Actions Documentation](https://docs.github.com/actions)
- [Azure App Service Documentation](https://docs.microsoft.com/azure/app-service/)
- [Terraform Azure Provider](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)
- [Docker Best Practices](https://docs.docker.com/develop/dev-best-practices/)
- [.NET Deployment Guide](https://docs.microsoft.com/dotnet/core/deploying/)

---

## Change Log

| Date | Version | Description | Author |
|------|---------|-------------|--------|
| 2024-02-16 | 1.0.0 | Initial CI/CD pipeline documentation | DevOps Team |

---

**Document Owner**: DevOps Team
**Last Updated**: February 16, 2024
**Next Review**: March 16, 2024
