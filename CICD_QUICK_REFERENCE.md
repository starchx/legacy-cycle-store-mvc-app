# CI/CD Pipeline Quick Reference

## 🚀 Quick Commands

### Docker Compose (Local Development)

```bash
# Start everything
docker-compose up -d

# Start with monitoring
docker-compose --profile monitoring up -d

# Stop everything
docker-compose down

# View logs
docker-compose logs -f cyclestore-web

# Rebuild
docker-compose up --build -d
```

### Deployment Script

```bash
# Full deployment
./scripts/deploy.sh full --environment development

# Just build
./scripts/deploy.sh build

# Run tests
./scripts/deploy.sh test

# Deploy only
./scripts/deploy.sh deploy --environment staging

# Deploy with blue-green
./scripts/deploy.sh deploy-swap --environment production

# Rollback
./scripts/deploy.sh rollback --environment production
```

### Terraform

```bash
# Initialize
cd infrastructure/terraform && terraform init

# Plan changes
terraform plan -var-file="development.tfvars"

# Apply infrastructure
terraform apply -var-file="production.tfvars"

# Show current state
terraform show

# Destroy (careful!)
terraform destroy -var-file="development.tfvars"
```

### Database Migrations

```bash
# Add migration
dotnet ef migrations add MigrationName \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web

# Update database
dotnet ef database update \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web

# Rollback migration
dotnet ef database update PreviousMigration \
  --project CycleStore.Infrastructure \
  --startup-project CycleStore.Web
```

## 🔄 Pipeline Triggers

| Workflow | Trigger | Purpose |
|----------|---------|---------|
| CI | Push/PR to main, develop, feature/* | Build, test, analyze, scan |
| CD | CI completion on main/develop/release | Deploy to environments |
| Tests | Push/PR to main, develop | Run test suite |
| Infrastructure | Changes to infrastructure/** | Deploy/update infrastructure |

## 🌍 Environments

| Environment | URL | Branch | Auto-Deploy | Approval |
|------------|-----|--------|-------------|----------|
| Development | cyclestore-dev.azurewebsites.net | develop | ✅ | ❌ |
| Staging | cyclestore-staging.azurewebsites.net | release/* | ✅ | ❌ |
| Production | cyclestore.azurewebsites.net | main | ✅ | ✅ |

## 🔐 Required Secrets

### GitHub Repository Secrets

```bash
# CI
CODECOV_TOKEN
SONAR_TOKEN

# CD - Development
AZURE_CREDENTIALS_DEV
DB_CONNECTION_STRING_DEV

# CD - Staging
AZURE_CREDENTIALS_STAGING
DB_CONNECTION_STRING_STAGING

# CD - Production
AZURE_CREDENTIALS_PROD
DB_CONNECTION_STRING_PROD
SQL_ADMIN_USER
SQL_ADMIN_PASSWORD
STORAGE_ACCOUNT_KEY
SLACK_WEBHOOK

# Infrastructure
TF_STATE_RESOURCE_GROUP
TF_STATE_STORAGE_ACCOUNT
ALERT_EMAIL
```

## 📊 Health Checks

```bash
# Health endpoint
curl https://cyclestore.azurewebsites.net/health

# Readiness
curl https://cyclestore.azurewebsites.net/health/ready

# Liveness
curl https://cyclestore.azurewebsites.net/health/live
```

## 🔧 Rollback Procedures

### Azure Portal (GUI)
1. Go to App Service → Deployment slots
2. Click "Swap"
3. Select source/target slots
4. Confirm swap

### Azure CLI
```bash
# Swap slots back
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

### Database Rollback
```bash
# Restore from backup
az sql db restore \
  --resource-group cyclestore-prod-rg \
  --server cyclestore-sql-server \
  --name CycleStoreDB \
  --dest-name CycleStoreDB \
  --time "2024-01-01T12:00:00Z"
```

## 🐛 Troubleshooting

### Pipeline Failing?

1. **Check logs**: GitHub Actions → Select run → View details
2. **Check secrets**: Settings → Secrets → Verify all secrets exist
3. **Test locally**: Run build/test commands locally
4. **Check Azure**: Verify resources are accessible

### Deployment Failing?

1. **Check App Service logs**: Azure Portal → Log stream
2. **Check Application Insights**: Look for exceptions
3. **Verify connection strings**: Key Vault access
4. **Test health endpoint**: `curl -v https://app-url/health`

### Container Issues?

```bash
# Check container status
docker ps -a

# View container logs
docker logs <container-name>

# Inspect container
docker inspect <container-name>

# Restart container
docker restart <container-name>

# Clean up
docker system prune -a
```

## 📦 Build & Test Locally

```bash
# Restore packages
dotnet restore CycleStore.sln

# Build solution
dotnet build CycleStore.sln --configuration Release

# Run tests
dotnet test CycleStore.sln --configuration Release

# Run with coverage
dotnet test --collect:"XPlat Code Coverage"

# Build Docker image
docker build -t cyclestore-web:local .

# Run Docker container
docker run -p 8080:8080 \
  -e ASPNETCORE_ENVIRONMENT=Development \
  cyclestore-web:local
```

## 🔍 Monitoring

### Access Points

- **Application Insights**: Azure Portal → cyclestore-{env}-ai
- **Log Analytics**: Azure Portal → cyclestore-{env}-law
- **App Service Logs**: Azure Portal → App Service → Log stream
- **Seq (local)**: http://localhost:5341
- **Prometheus (local)**: http://localhost:9090
- **Grafana (local)**: http://localhost:3000

### Common Queries

```kusto
# Recent exceptions (Log Analytics)
exceptions
| where timestamp > ago(1h)
| order by timestamp desc
| take 100

# Failed requests
requests
| where success == false
| where timestamp > ago(1h)
| summarize count() by resultCode

# Slow requests
requests
| where duration > 3000
| order by timestamp desc
```

## 🎯 Feature Flags

### Toggle Feature
```json
{
  "FeatureManagement": {
    "NewFeature": true
  }
}
```

### Update in Azure
```bash
# Via App Configuration
az appconfig kv set \
  --name cyclestore-config \
  --key "FeatureManagement:NewFeature" \
  --value "true"
```

## 📞 Support Contacts

- **Pipeline Issues**: DevOps Team
- **Infrastructure**: Cloud Team
- **Security**: Security Team
- **Application**: Development Team

## 🔗 Quick Links

- [Full Documentation](./CICD.md)
- [Infrastructure Guide](./infrastructure/README.md)
- [Deployment Guide](./DEPLOYMENT.md)
- [GitHub Actions](https://github.com/your-org/cyclestore/actions)
- [Azure Portal](https://portal.azure.com)
- [SonarCloud](https://sonarcloud.io)
- [Codecov](https://codecov.io)

## 💡 Tips

1. **Always test in development first**
2. **Check logs before and after deployment**
3. **Monitor Application Insights after production deploy**
4. **Keep rollback scripts handy**
5. **Document any manual steps**
6. **Use feature flags for risky changes**
7. **Test rollback procedures regularly**
8. **Keep secrets rotated (90 days)**

---

**Last Updated**: February 16, 2024
