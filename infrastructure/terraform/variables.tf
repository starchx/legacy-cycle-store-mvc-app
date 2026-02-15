variable "project_name" {
  description = "Name of the project"
  type        = string
  default     = "cyclestore"
}

variable "environment" {
  description = "Environment name (development, staging, production)"
  type        = string
  validation {
    condition     = contains(["development", "staging", "production"], var.environment)
    error_message = "Environment must be development, staging, or production."
  }
}

variable "location" {
  description = "Azure region for resources"
  type        = string
  default     = "East US"
}

variable "common_tags" {
  description = "Common tags to apply to all resources"
  type        = map(string)
  default = {
    Project     = "CycleStore"
    ManagedBy   = "Terraform"
    Application = "CycleStore Web"
  }
}

variable "app_service_sku" {
  description = "SKU for App Service Plan"
  type        = string
  default     = "P1v3"
}

variable "sql_admin_username" {
  description = "SQL Server administrator username"
  type        = string
  sensitive   = true
}

variable "sql_admin_password" {
  description = "SQL Server administrator password"
  type        = string
  sensitive   = true
}

variable "sql_azuread_admin_login" {
  description = "Azure AD administrator login for SQL Server"
  type        = string
}

variable "sql_azuread_admin_object_id" {
  description = "Azure AD administrator object ID for SQL Server"
  type        = string
}

variable "sql_database_sku" {
  description = "SKU for SQL Database"
  type        = string
  default     = "S1"
}

variable "redis_capacity" {
  description = "Redis cache capacity"
  type        = number
  default     = 1
}

variable "redis_family" {
  description = "Redis cache family"
  type        = string
  default     = "C"
}

variable "redis_sku" {
  description = "Redis cache SKU"
  type        = string
  default     = "Standard"
}

variable "alert_email" {
  description = "Email address for alerts"
  type        = string
}

variable "allowed_origins" {
  description = "Allowed CORS origins"
  type        = list(string)
  default     = ["*"]
}
