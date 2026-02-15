# Infrastructure as Code

This directory contains Infrastructure as Code (IaC) configurations for deploying CycleStore to Azure.

## Directory Structure

```
infrastructure/
├── terraform/              # Terraform configurations
│   ├── main.tf            # Main infrastructure definition
│   ├── variables.tf       # Input variables
│   ├── outputs.tf         # Output values
│   └── terraform.tfvars.example  # Example variable values
└── README.md              # This file
```

## Prerequisites

### Required Tools

1. **Terraform** (>= 1.5.0)
   ```bash
   # Install via Homebrew (macOS)
   brew install terraform

   # Or download from https://www.terraform.io/downloads
   ```

2. **Azure CLI** (>= 2.50.0)
   ```bash
   # Install via Homebrew (macOS)
   brew install azure-cli

   # Or download from https://docs.microsoft.com/cli/azure/install-azure-cli
   ```

3. **Azure Subscription**
   - Active Azure subscription with appropriate permissions
   - Contributor role at subscription or resource group level

## Quick Start

### 1. Azure Authentication

Login to Azure:
```bash
az login
```

Set your subscription:
```bash
az account set --subscription "<your-subscription-id>"
```

### 2. Configure Terraform Backend

Create a storage account for Terraform state:

```bash
# Variables
RESOURCE_GROUP_NAME="cyclestore-terraform-rg"
STORAGE_ACCOUNT_NAME="cyclestoreterraform"
CONTAINER_NAME="tfstate"
LOCATION="eastus"

# Create resource group
az group create --name $RESOURCE_GROUP_NAME --location $LOCATION

# Create storage account
az storage account create \
  --resource-group $RESOURCE_GROUP_NAME \
  --name $STORAGE_ACCOUNT_NAME \
  --sku Standard_LRS \
  --encryption-services blob

# Create blob container
az storage container create \
  --name $CONTAINER_NAME \
  --account-name $STORAGE_ACCOUNT_NAME
```

### 3. Configure Variables

Create environment-specific variable files:

```bash
cd terraform

# Copy example file
cp terraform.tfvars.example development.tfvars

# Edit with your values
vim development.tfvars
```

Example `development.tfvars`:
```hcl
project_name = "cyclestore"
environment  = "development"
location     = "East US"

app_service_sku = "B1"
sql_admin_username = "sqladmin"
sql_admin_password = "YourStrongPassword123!"
sql_azuread_admin_login = "admin@yourdomain.com"
sql_azuread_admin_object_id = "your-object-id"
sql_database_sku = "S0"

redis_capacity = 0
redis_family   = "C"
redis_sku      = "Basic"

alert_email = "alerts@yourdomain.com"

allowed_origins = ["https://localhost:5000"]
```

### 4. Initialize Terraform

```bash
cd terraform
terraform init
```

This will:
- Download required providers
- Configure remote state backend
- Prepare working directory

### 5. Plan Infrastructure

Preview changes:
```bash
terraform plan -var-file="development.tfvars"
```

Review the plan carefully to ensure:
- Correct resources are being created
- No unintended deletions
- Configuration matches expectations

### 6. Apply Infrastructure

Deploy infrastructure:
```bash
terraform apply -var-file="development.tfvars"
```

Type `yes` when prompted to confirm.

### 7. Verify Deployment

After successful apply, Terraform will output important values:

```bash
Outputs:

app_service_name = "cyclestore-development-app"
app_service_url = "https://cyclestore-development-app.azurewebsites.net"
sql_server_fqdn = "cyclestore-development-sql.database.windows.net"
...
```

Test the deployed infrastructure:
```bash
# Get the app URL
APP_URL=$(terraform output -raw app_service_url)

# Check health endpoint (after deploying application)
curl -I $APP_URL/health
```

## Environment-Specific Deployments

### Development

```bash
terraform workspace new development
terraform workspace select development
terraform apply -var-file="development.tfvars"
```

Configuration:
- Basic SKUs for cost savings
- Minimal redundancy
- Shorter retention periods
- Less restrictive network rules

### Staging

```bash
terraform workspace new staging
terraform workspace select staging
terraform apply -var-file="staging.tfvars"
```

Configuration:
- Standard SKUs
- Some redundancy
- Moderate retention periods
- Production-like settings

### Production

```bash
terraform workspace new production
terraform workspace select production
terraform apply -var-file="production.tfvars"
```

Configuration:
- Premium SKUs
- High availability and redundancy
- Long retention periods
- Strict security and network rules
- Multiple deployment slots

## Resource Overview

### Resources Created

| Resource Type | Purpose | SKU Options |
|--------------|---------|-------------|
| Resource Group | Logical container | N/A |
| App Service Plan | Compute hosting | B1, S1, P1v3 |
| App Service | Web application | N/A |
| Deployment Slots | Blue-green deployment | N/A |
| SQL Server | Database server | N/A |
| SQL Database | Application database | Basic, S0-S3, P1-P6 |
| Redis Cache | Distributed cache | Basic, Standard, Premium |
| Application Insights | Monitoring and telemetry | N/A |
| Log Analytics | Centralized logging | N/A |
| Key Vault | Secret management | Standard, Premium |
| Storage Account | Backups and files | Standard_LRS, Standard_GRS |
| Monitor Alerts | Automated alerting | N/A |

### Cost Estimation

**Development Environment** (~$50-100/month):
- App Service: B1 (~$13/month)
- SQL Database: S0 (~$15/month)
- Redis: Basic C0 (~$16/month)
- Other services: ~$10-50/month

**Production Environment** (~$300-500/month):
- App Service: P1v3 (~$146/month)
- SQL Database: S3 (~$150/month)
- Redis: Standard C1 (~$75/month)
- Other services: ~$50-100/month

Use Azure Pricing Calculator for accurate estimates: https://azure.microsoft.com/pricing/calculator/

## Security Best Practices

### Secret Management

Never commit secrets to version control:
```bash
# Use .gitignore
echo "*.tfvars" >> .gitignore
echo "!terraform.tfvars.example" >> .gitignore
```

Store secrets in environment variables:
```bash
export TF_VAR_sql_admin_password="YourStrongPassword"
```

Or use Azure Key Vault:
```bash
# Retrieve secret from Key Vault
export TF_VAR_sql_admin_password=$(az keyvault secret show \
  --vault-name my-keyvault \
  --name sql-admin-password \
  --query value -o tsv)
```

### Access Control

Configure Terraform to use managed identity or service principal:

```bash
# Create service principal for Terraform
az ad sp create-for-rbac \
  --name "terraform-cyclestore" \
  --role Contributor \
  --scopes /subscriptions/<subscription-id>

# Use in CI/CD
export ARM_CLIENT_ID="<appId>"
export ARM_CLIENT_SECRET="<password>"
export ARM_TENANT_ID="<tenant>"
export ARM_SUBSCRIPTION_ID="<subscription-id>"
```

## Common Operations

### Update Infrastructure

Make changes to Terraform files and apply:
```bash
terraform plan -var-file="production.tfvars"
terraform apply -var-file="production.tfvars"
```

### Import Existing Resources

Import manually created resources:
```bash
terraform import azurerm_resource_group.main /subscriptions/<sub-id>/resourceGroups/my-rg
```

### Destroy Infrastructure

⚠️ **Warning**: This will delete all resources!

```bash
terraform destroy -var-file="development.tfvars"
```

### State Management

View current state:
```bash
terraform show
```

List resources in state:
```bash
terraform state list
```

Remove resource from state (doesn't delete actual resource):
```bash
terraform state rm azurerm_resource_group.main
```

### Troubleshooting

Lock issues:
```bash
# Force unlock (use with caution)
terraform force-unlock <lock-id>
```

Refresh state:
```bash
terraform refresh -var-file="development.tfvars"
```

Validate configuration:
```bash
terraform validate
```

Format configuration:
```bash
terraform fmt -recursive
```

## CI/CD Integration

### GitHub Actions

The Terraform configuration is automatically applied via GitHub Actions. See `.github/workflows/infrastructure.yml` for details.

Required GitHub Secrets:
- `AZURE_CREDENTIALS`: Azure service principal JSON
- `TF_VAR_sql_admin_password`: SQL admin password
- `TF_VAR_alert_email`: Alert email address

### Manual Approval

Production deployments require manual approval in GitHub Actions.

## Monitoring and Maintenance

### View Logs

```bash
# Terraform logs
export TF_LOG=DEBUG
terraform apply -var-file="development.tfvars"

# Azure resource logs
az monitor log-analytics query \
  --workspace <workspace-id> \
  --analytics-query "AzureActivity | limit 10"
```

### Cost Analysis

```bash
# View cost analysis
az consumption usage list --output table

# Set budget alerts in Azure Portal
```

### Health Checks

```bash
# Check App Service health
az webapp show \
  --resource-group cyclestore-production-rg \
  --name cyclestore-production-app \
  --query "state"

# Check SQL Database
az sql db show \
  --resource-group cyclestore-production-rg \
  --server cyclestore-production-sql \
  --name cyclestore-production-db \
  --query "status"
```

## Additional Resources

- [Terraform Azure Provider Documentation](https://registry.terraform.io/providers/hashicorp/azurerm/latest/docs)
- [Azure Architecture Center](https://docs.microsoft.com/azure/architecture/)
- [Terraform Best Practices](https://www.terraform.io/docs/cloud/guides/recommended-practices/index.html)
- [Azure Well-Architected Framework](https://docs.microsoft.com/azure/architecture/framework/)

## Support

For issues or questions:
- Infrastructure Team: infrastructure@example.com
- Documentation: See `/docs` folder
- Internal Wiki: https://wiki.example.com/cyclestore
