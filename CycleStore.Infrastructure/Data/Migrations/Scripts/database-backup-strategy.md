# Database Backup Strategy

## Overview
This document outlines the comprehensive backup strategy for the CycleStore database, including backup types, schedules, retention policies, and disaster recovery procedures.

## Backup Types

### 1. Full Backups
**Purpose:** Complete backup of the entire database
**Frequency:** Daily at 2:00 AM
**Retention:** 30 days
**Size:** ~100MB - 10GB (depends on data growth)

**SQL Command:**
```sql
BACKUP DATABASE [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_Full_' + CONVERT(VARCHAR(8), GETDATE(), 112) + '.bak'
WITH
    FORMAT,
    COMPRESSION,
    STATS = 10,
    NAME = 'CYCLE_STORE-Full Database Backup',
    DESCRIPTION = 'Full backup of CYCLE_STORE database';
```

### 2. Differential Backups
**Purpose:** Backup of data changed since last full backup
**Frequency:** Every 6 hours
**Retention:** 7 days
**Size:** ~10MB - 1GB (varies)

**SQL Command:**
```sql
BACKUP DATABASE [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_Diff_' + CONVERT(VARCHAR(8), GETDATE(), 112) + '_' + REPLACE(CONVERT(VARCHAR(5), GETDATE(), 108), ':', '') + '.bak'
WITH
    DIFFERENTIAL,
    COMPRESSION,
    STATS = 10,
    NAME = 'CYCLE_STORE-Differential Database Backup',
    DESCRIPTION = 'Differential backup of CYCLE_STORE database';
```

### 3. Transaction Log Backups
**Purpose:** Backup of transaction log for point-in-time recovery
**Frequency:** Every 15 minutes
**Retention:** 7 days
**Size:** ~1MB - 100MB per backup

**SQL Command:**
```sql
BACKUP LOG [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_Log_' + CONVERT(VARCHAR(8), GETDATE(), 112) + '_' + REPLACE(CONVERT(VARCHAR(8), GETDATE(), 108), ':', '') + '.trn'
WITH
    COMPRESSION,
    STATS = 10,
    NAME = 'CYCLE_STORE-Transaction Log Backup',
    DESCRIPTION = 'Transaction log backup of CYCLE_STORE database';
```

### 4. Pre-Migration Backups
**Purpose:** Safety backup before applying migrations
**Frequency:** Before each migration deployment
**Retention:** 90 days
**Size:** Varies

**SQL Command:**
```sql
BACKUP DATABASE [CYCLE_STORE]
TO DISK = 'C:\Backups\CYCLE_STORE_PreMigration_' + CONVERT(VARCHAR(8), GETDATE(), 112) + '_' + REPLACE(CONVERT(VARCHAR(8), GETDATE(), 108), ':', '') + '.bak'
WITH
    FORMAT,
    COMPRESSION,
    COPY_ONLY,
    STATS = 10,
    NAME = 'CYCLE_STORE-Pre-Migration Backup',
    DESCRIPTION = 'Pre-migration safety backup';
```

---

## Backup Schedule

| Backup Type | Frequency | Time (UTC) | Retention | Priority |
|-------------|-----------|------------|-----------|----------|
| Full | Daily | 02:00 | 30 days | High |
| Differential | Every 6 hours | 02:00, 08:00, 14:00, 20:00 | 7 days | Medium |
| Transaction Log | Every 15 minutes | Every :00, :15, :30, :45 | 7 days | High |
| Pre-Migration | Before migrations | As needed | 90 days | Critical |

---

## Backup Storage

### Primary Storage
- **Location:** Local disk on database server
- **Path:** `C:\Backups\` (Windows) or `/var/backups/cyclestore/` (Linux)
- **Capacity:** Minimum 500GB free space
- **Performance:** SSD preferred for faster backup/restore

### Secondary Storage (Off-site)
- **Location:** Cloud storage (Azure Blob Storage, AWS S3, etc.)
- **Replication:** Automatic sync every hour
- **Retention:** Same as primary + additional archival
- **Encryption:** AES-256 encryption at rest

### Archive Storage (Long-term)
- **Location:** Cold storage (Azure Archive, AWS Glacier)
- **Retention:** Monthly full backups for 7 years
- **Purpose:** Compliance and historical data

---

## Automated Backup Scripts

### PowerShell Script (Windows)

Save as `backup-database.ps1`:

```powershell
# Database Backup Script for CycleStore
param(
    [string]$BackupType = "Full",  # Full, Differential, or Log
    [string]$BackupPath = "C:\Backups",
    [string]$DatabaseName = "CYCLE_STORE",
    [string]$ServerInstance = "localhost",
    [int]$RetentionDays = 30
)

$ErrorActionPreference = "Stop"

# Create backup directory if it doesn't exist
if (-not (Test-Path $BackupPath)) {
    New-Item -ItemType Directory -Path $BackupPath -Force
}

# Generate backup filename with timestamp
$timestamp = Get-Date -Format "yyyyMMdd_HHmmss"
$backupFile = Join-Path $BackupPath "$DatabaseName`_$BackupType`_$timestamp.bak"

Write-Host "Starting $BackupType backup of $DatabaseName..."
Write-Host "Backup file: $backupFile"

try {
    # Build SQL command based on backup type
    $sqlCommand = switch ($BackupType) {
        "Full" {
            "BACKUP DATABASE [$DatabaseName] TO DISK = '$backupFile' WITH FORMAT, COMPRESSION, STATS = 10"
        }
        "Differential" {
            "BACKUP DATABASE [$DatabaseName] TO DISK = '$backupFile' WITH DIFFERENTIAL, COMPRESSION, STATS = 10"
        }
        "Log" {
            "BACKUP LOG [$DatabaseName] TO DISK = '$backupFile' WITH COMPRESSION, STATS = 10"
        }
        default {
            throw "Invalid backup type: $BackupType"
        }
    }

    # Execute backup
    Invoke-Sqlcmd -ServerInstance $ServerInstance -Query $sqlCommand -QueryTimeout 3600

    Write-Host "✓ Backup completed successfully!" -ForegroundColor Green

    # Get backup file info
    $fileInfo = Get-Item $backupFile
    Write-Host "Backup size: $([math]::Round($fileInfo.Length / 1MB, 2)) MB" -ForegroundColor Cyan

    # Clean up old backups
    Write-Host "`nCleaning up backups older than $RetentionDays days..."
    $oldBackups = Get-ChildItem -Path $BackupPath -Filter "$DatabaseName`_$BackupType`_*.bak" |
        Where-Object { $_.LastWriteTime -lt (Get-Date).AddDays(-$RetentionDays) }

    foreach ($oldBackup in $oldBackups) {
        Remove-Item $oldBackup.FullName -Force
        Write-Host "Removed old backup: $($oldBackup.Name)" -ForegroundColor Yellow
    }

    Write-Host "`n✓ Backup process completed successfully!" -ForegroundColor Green
    exit 0
}
catch {
    Write-Host "`n✗ Backup failed: $_" -ForegroundColor Red
    exit 1
}
```

### Bash Script (Linux)

Save as `backup-database.sh`:

```bash
#!/bin/bash

# Database Backup Script for CycleStore
BACKUP_TYPE="${1:-Full}"  # Full, Differential, or Log
BACKUP_PATH="${2:-/var/backups/cyclestore}"
DATABASE_NAME="CYCLE_STORE"
SERVER="localhost"
RETENTION_DAYS=30

# Create backup directory
mkdir -p "$BACKUP_PATH"

# Generate timestamp
TIMESTAMP=$(date +%Y%m%d_%H%M%S)
BACKUP_FILE="$BACKUP_PATH/${DATABASE_NAME}_${BACKUP_TYPE}_${TIMESTAMP}.bak"

echo "Starting $BACKUP_TYPE backup of $DATABASE_NAME..."
echo "Backup file: $BACKUP_FILE"

# Build SQL command
case "$BACKUP_TYPE" in
    "Full")
        SQL_CMD="BACKUP DATABASE [$DATABASE_NAME] TO DISK = '$BACKUP_FILE' WITH FORMAT, COMPRESSION, STATS = 10"
        ;;
    "Differential")
        SQL_CMD="BACKUP DATABASE [$DATABASE_NAME] TO DISK = '$BACKUP_FILE' WITH DIFFERENTIAL, COMPRESSION, STATS = 10"
        ;;
    "Log")
        SQL_CMD="BACKUP LOG [$DATABASE_NAME] TO DISK = '$BACKUP_FILE' WITH COMPRESSION, STATS = 10"
        ;;
    *)
        echo "✗ Invalid backup type: $BACKUP_TYPE"
        exit 1
        ;;
esac

# Execute backup
if sqlcmd -S "$SERVER" -Q "$SQL_CMD" -t 3600; then
    echo "✓ Backup completed successfully!"

    # Get file size
    FILE_SIZE=$(du -h "$BACKUP_FILE" | cut -f1)
    echo "Backup size: $FILE_SIZE"

    # Clean up old backups
    echo "Cleaning up backups older than $RETENTION_DAYS days..."
    find "$BACKUP_PATH" -name "${DATABASE_NAME}_${BACKUP_TYPE}_*.bak" -mtime +$RETENTION_DAYS -delete

    echo "✓ Backup process completed successfully!"
    exit 0
else
    echo "✗ Backup failed!"
    exit 1
fi
```

---

## Scheduled Tasks

### Windows Task Scheduler

```powershell
# Create scheduled task for full backup
$action = New-ScheduledTaskAction -Execute "PowerShell.exe" -Argument "-File C:\Scripts\backup-database.ps1 -BackupType Full"
$trigger = New-ScheduledTaskTrigger -Daily -At 2:00AM
$principal = New-ScheduledTaskPrincipal -UserId "SYSTEM" -LogonType ServiceAccount -RunLevel Highest
Register-ScheduledTask -TaskName "CycleStore-DailyFullBackup" -Action $action -Trigger $trigger -Principal $principal
```

### Linux Cron Jobs

```bash
# Edit crontab
crontab -e

# Add backup schedules
# Full backup daily at 2 AM
0 2 * * * /usr/local/bin/backup-database.sh Full >> /var/log/cyclestore-backup.log 2>&1

# Differential backup every 6 hours
0 */6 * * * /usr/local/bin/backup-database.sh Differential >> /var/log/cyclestore-backup.log 2>&1

# Transaction log backup every 15 minutes
*/15 * * * * /usr/local/bin/backup-database.sh Log >> /var/log/cyclestore-backup.log 2>&1
```

---

## Backup Verification

### Automated Verification
```sql
-- Verify backup integrity
RESTORE VERIFYONLY
FROM DISK = 'C:\Backups\CYCLE_STORE_Full_20250101.bak'
WITH STATS = 10;

-- Check backup history
SELECT TOP 10
    database_name,
    backup_start_date,
    backup_finish_date,
    DATEDIFF(SECOND, backup_start_date, backup_finish_date) AS duration_seconds,
    backup_size / 1024 / 1024 AS backup_size_mb,
    compressed_backup_size / 1024 / 1024 AS compressed_size_mb,
    type,
    first_lsn,
    last_lsn
FROM msdb.dbo.backupset
WHERE database_name = 'CYCLE_STORE'
ORDER BY backup_finish_date DESC;
```

### Monthly Test Restore
Perform a test restore to a separate environment monthly to ensure backups are valid.

---

## Disaster Recovery Procedures

### Complete Database Recovery

1. **Restore Full Backup**
   ```sql
   RESTORE DATABASE [CYCLE_STORE]
   FROM DISK = 'C:\Backups\CYCLE_STORE_Full_20250101.bak'
   WITH NORECOVERY, REPLACE, STATS = 10;
   ```

2. **Restore Latest Differential (if available)**
   ```sql
   RESTORE DATABASE [CYCLE_STORE]
   FROM DISK = 'C:\Backups\CYCLE_STORE_Diff_20250101_1400.bak'
   WITH NORECOVERY, STATS = 10;
   ```

3. **Restore Transaction Logs (in sequence)**
   ```sql
   RESTORE LOG [CYCLE_STORE]
   FROM DISK = 'C:\Backups\CYCLE_STORE_Log_20250101_140000.trn'
   WITH NORECOVERY, STATS = 10;

   -- Repeat for each subsequent log backup
   ```

4. **Complete Recovery**
   ```sql
   RESTORE DATABASE [CYCLE_STORE] WITH RECOVERY;
   ```

### Point-in-Time Recovery

```sql
-- Restore to specific point in time
RESTORE DATABASE [CYCLE_STORE]
FROM DISK = 'C:\Backups\CYCLE_STORE_Full_20250101.bak'
WITH NORECOVERY, REPLACE;

RESTORE LOG [CYCLE_STORE]
FROM DISK = 'C:\Backups\CYCLE_STORE_Log_20250101_140000.trn'
WITH NORECOVERY, STOPAT = '2025-01-01 14:30:00';

RESTORE DATABASE [CYCLE_STORE] WITH RECOVERY;
```

---

## Monitoring and Alerts

### Monitor Backup Status
```sql
-- Check last backup date for each type
SELECT
    database_name,
    type,
    MAX(backup_finish_date) AS last_backup,
    DATEDIFF(HOUR, MAX(backup_finish_date), GETDATE()) AS hours_since_backup
FROM msdb.dbo.backupset
WHERE database_name = 'CYCLE_STORE'
GROUP BY database_name, type
ORDER BY type;
```

### Alert Conditions
- No full backup in last 25 hours
- No differential backup in last 7 hours
- No transaction log backup in last 20 minutes
- Backup failure
- Backup size anomaly (too small/large)
- Insufficient disk space

---

## Best Practices

1. **Test Restores Regularly**
   - Monthly test restores to verify backup integrity
   - Annual full disaster recovery drill

2. **Monitor Backup Size**
   - Track backup size trends
   - Alert on significant deviations

3. **Secure Backup Files**
   - Encrypt backup files
   - Restrict access to backup location
   - Use separate credentials for backup operations

4. **Geographic Redundancy**
   - Store backups in multiple geographic locations
   - Use cloud storage for off-site backups

5. **Document Recovery Procedures**
   - Keep recovery procedures updated
   - Train team members on recovery process
   - Test recovery procedures regularly

6. **Backup Before Changes**
   - Always backup before schema changes
   - Backup before major data imports/updates
   - Keep pre-migration backups longer

---

## Troubleshooting

### Backup Fails with Insufficient Space
```sql
-- Check available disk space
EXEC xp_fixeddrives;

-- Reduce backup retention or move old backups to archive
```

### Backup Takes Too Long
- Consider differential or log backups between full backups
- Use backup compression
- Upgrade hardware (faster disks)
- Backup during off-peak hours

### Cannot Restore Backup
- Verify backup file integrity
- Check SQL Server version compatibility
- Ensure sufficient disk space
- Review error logs for specific issues

---

## Compliance and Auditing

### Retention Requirements
- **Production Data:** 30 days online, 7 years archived
- **Development/Staging:** 7 days
- **Pre-Migration:** 90 days

### Audit Trail
All backup operations should be logged including:
- Timestamp
- Backup type
- File location
- File size
- Duration
- Success/failure status
- User who initiated backup

---

**Last Updated:** 2025-01-01
**Document Owner:** Infrastructure Team
**Review Schedule:** Quarterly
