# För att göra .ps1-filen körbar, kör följande kommando i PowerShell (Behöver bara köras första gången):
# Set-ExecutionPolicy -ExecutionPolicy RemoteSigned -Scope CurrentUser

#If EFC tools needs update use:
#dotnet tool update --global dotnet-ef

# To execute:
# .\database-rebuild-all.ps1 databasename [sqlserver|mysql|postgresql] [docker|azure|loopia] [root|dbo|supusr|usr|gstusr] [appsettingsFolder]

# example:
# .\database-rebuild-all.ps1 sql-friends sqlserver docker dbo ../AppWebApi
# .\database-rebuild-all.ps1 sql-friends sqlserver docker dbo ../AppRazor
# .\database-rebuild-all.ps1 sql-friends sqlserver docker dbo ../AppMvc

# Exit immediately if any command fails

param(
    [Parameter(Mandatory=$true)]
    [string]$DatabaseName,

    [Parameter(Mandatory=$true)]
    [ValidateSet("sqlserver", "mysql", "postgresql")]
    [string]$DatabaseType,

    [Parameter(Mandatory=$true)]
    [ValidateSet("docker", "azure", "loopia")]
    [string]$DeploymentTarget,

    [Parameter(Mandatory=$true)]
    [ValidateSet("root", "dbo", "supusr", "usr", "gstusr")]
    [string]$UserLevel,

    [Parameter(Mandatory=$true)]
    [string]$AppSettingsFolder
)

# Resolve absolute path for AppSettingsFolder
$AppSettingsFolder = Resolve-Path $AppSettingsFolder | Select-Object -ExpandProperty Path

#Set Database Context
switch ($DatabaseType) {
    "sqlserver" { $DBContext = "SqlServerDbContext"; $DbTypeFolderName = "sqlserver" }
    "mysql" { $DBContext = "mysqlDbContext"; $DbTypeFolderName = "mysql" }
    "postgresql" { $DBContext = "PostgresDbContext"; $DbTypeFolderName = "postgres" }
}

#set UseDataSetWithTag to "<db_name>.<db_type>.<env>" in appsettings.json
$AppSettingsPath = Join-Path $AppSettingsFolder "appsettings.json"
$pattern = '"UseDataSetWithTag"\s*:\s*"[^"]*"'
$replacement = '"UseDataSetWithTag": "' + $DatabaseName + '.' + $DatabaseType + '.' + $DeploymentTarget + '"'
(Get-Content -Path $AppSettingsPath) -replace $pattern, $replacement | Set-Content -Path $AppSettingsPath

#set DefaultDataUser to specified user level in appsettings.json
$Content = Get-Content $AppSettingsPath -Raw
$UpdatedContent = $Content -replace '"DefaultDataUser":\s*"[^"]*"', ('"DefaultDataUser": "' + $UserLevel + '"')
Set-Content $AppSettingsPath $UpdatedContent

if ($DeploymentTarget -eq "docker") {
    #drop any database
    $env:EFC_AppSettingsFolder = $AppSettingsFolder
    dotnet ef database drop -f -c $DBContext -p ../DbContext -s ../DbContext
}

#remove any migration
Remove-Item -Recurse -Force ../DbContext/Migrations/$DBContext -ErrorAction SilentlyContinue

#make a full new migration
$env:EFC_AppSettingsFolder = $AppSettingsFolder
dotnet ef migrations add miInitial -c $DBContext -p ../DbContext -s ../DbContext -o ../DbContext/Migrations/$DBContext

#update the database from the migration
$env:EFC_AppSettingsFolder = $AppSettingsFolder
dotnet ef database update -c $DBContext -p ../DbContext -s ../DbContext

#initialize the database with seed data
$InitScriptPath = Join-Path (Resolve-Path "../DbContext/SqlScripts").Path "$DbTypeFolderName/initDatabase.sql"
if (Test-Path $InitScriptPath) {
    Write-Host "Running initialization script: $InitScriptPath"

    # Read connection string from appsettings.json and secrets.json
    $AppSettings = Get-Content $AppSettingsPath | ConvertFrom-Json
    $ConnectionStringKey = "$DatabaseName.$DatabaseType.$DeploymentTarget.$UserLevel"
    $ConnectionString = $AppSettings.ConnectionStrings.$ConnectionStringKey

    # If not found in appsettings.json, try to read from user secrets
    if ($null -eq $ConnectionString) {
        Write-Host "Connection string not found in appsettings.json, checking user secrets..."
        
        # Extract UserSecretsId from Configuration.csproj
        $ConfigCsprojPath = Resolve-Path "../Configuration/Configuration.csproj"
        if (Test-Path $ConfigCsprojPath) {
            $ConfigContent = Get-Content $ConfigCsprojPath -Raw
            if ($ConfigContent -match '<UserSecretsId>([^<]+)</UserSecretsId>') {
                $UserSecretsId = $matches[1]
                $SecretsPath = Join-Path $env:APPDATA "Microsoft\UserSecrets\$UserSecretsId\secrets.json"
                
                if (Test-Path $SecretsPath) {
                    $Secrets = Get-Content $SecretsPath | ConvertFrom-Json
                    $ConnectionString = $Secrets.ConnectionStrings.$ConnectionStringKey
                    
                    if ($null -ne $ConnectionString) {
                        Write-Host "Found connection string in user secrets."
                    }
                } else {
                    Write-Host "User secrets file not found at: $SecretsPath"
                }
            }
        }
    }

    if ($null -eq $ConnectionString) {
        Write-Host "Warning: Connection string not found for key: $ConnectionStringKey"
    } else {
        # Execute the initialization script based on database type
        switch ($DatabaseType) {
            "sqlserver" {
                # Parse SQL Server connection string
                $ConnParts = @{}
                $ConnectionString -split ';' | ForEach-Object {
                    if ($_ -match '=') {
                        $key, $value = $_ -split '=', 2
                        $ConnParts[$key.Trim()] = $value.Trim()
                    }
                }
                $Server = $ConnParts['Data Source']
                $UserId = $ConnParts['User ID']
                $Password = $ConnParts['Pwd']
                $Database = $ConnParts['Initial Catalog']

                sqlcmd -S $Server -U $UserId -P $Password -i $InitScriptPath -d $Database
            }
            "mysql" {
                # Parse MySQL connection string
                $ConnParts = @{}
                $ConnectionString -split ';' | ForEach-Object {
                    if ($_ -match '=') {
                        $key, $value = $_ -split '=', 2
                        $ConnParts[$key.Trim()] = $value.Trim()
                    }
                }
                $Server = $ConnParts['server']
                $UserId = $ConnParts['uid']
                $Password = $ConnParts['pwd']
                $Database = $ConnParts['database']

                Get-Content $InitScriptPath | mysql -h $Server -u $UserId -p"$Password" $Database
            }
            "postgresql" {
                # Parse PostgreSQL connection string
                $ConnParts = @{}
                $ConnectionString -split ';' | ForEach-Object {
                    if ($_ -match '=') {
                        $key, $value = $_ -split '=', 2
                        $ConnParts[$key.Trim()] = $value.Trim()
                    }
                }
                $Server = $ConnParts['Server']
                $Port = $ConnParts['Port']
                $UserId = $ConnParts['Username']
                $Password = $ConnParts['Password']
                $Database = $ConnParts['Database']

                $env:PGPASSWORD = $Password
                psql -h $Server -p $Port -U $UserId -d $Database -f $InitScriptPath
                Remove-Item env:PGPASSWORD
            }
        }
        Write-Host "Database initialization completed."
    }
} else {
    Write-Host "Warning: Initialization script not found at $InitScriptPath"
}

