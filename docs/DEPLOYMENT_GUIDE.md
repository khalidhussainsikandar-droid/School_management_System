# School Management System - Deployment Guide

## Prerequisites

- .NET 8 SDK
- SQL Server (2019+ or Azure SQL Database)
- IIS (optional, for Windows Server deployment)
- Azure account (optional, for cloud deployment)

---

## 1. Local Development Setup

### Step 1: Clone and Restore
```bash
cd School_management_System
dotnet restore
```

### Step 2: Configure Connection String
Edit `appsettings.Development.json` or use User Secrets:
```bash
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=.;Database=SchoolManagementSystem;Trusted_Connection=True;TrustServerCertificate=True"
```

### Step 3: Run Migrations
```bash
dotnet ef database update --project School_management_System
```
*If dotnet-ef is not installed:*
```bash
dotnet tool install --global dotnet-ef
```

### Step 4: Run Application
```bash
dotnet run
```
Navigate to `https://localhost:5001` (or the port shown).

**Default Admin Login:**
- Email: `admin@school.com`
- Password: `Admin@123`
- **Change this immediately in production!**

---

## 2. Production Configuration

### appsettings.Production.json
Create or update:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=SchoolManagementSystem;User Id=YOUR_USER;Password=YOUR_PASSWORD;TrustServerCertificate=True;Encrypt=True"
  },
  "SmtpSettings": {
    "Host": "smtp.yourprovider.com",
    "Port": 587,
    "UserName": "your-email@domain.com",
    "Password": "your-app-password",
    "FromEmail": "noreply@yourschool.com"
  },
  "Logging": {
    "LogLevel": {
      "Default": "Warning",
      "Microsoft.AspNetCore": "Warning"
    }
  }
}
```

### Environment Variables (Recommended for Production)
Store sensitive data in environment variables:
- `ConnectionStrings__DefaultConnection`
- `SmtpSettings__UserName`
- `SmtpSettings__Password`

---

## 3. Database Backup Strategy

### SQL Server Backup Script
```sql
BACKUP DATABASE SchoolManagementSystem
TO DISK = 'C:\Backups\SMS_Backup.bak'
WITH FORMAT, COMPRESSION, INIT;
```

### Automated Backup (Windows Task Scheduler)
1. Create a batch file `backup_db.bat`:
```batch
sqlcmd -S localhost -Q "BACKUP DATABASE SchoolManagementSystem TO DISK='C:\Backups\SMS_%date:~-4,4%%date:~-10,2%%date:~-7,2%.bak'"
```
2. Schedule to run daily.

---

## 4. Azure App Service Deployment

### Step 1: Create Resources
- Azure App Service (Web App)
- Azure SQL Database
- App Service Plan (B1 or higher for production)

### Step 2: Configure Azure SQL
1. Create firewall rules to allow Azure services.
2. Note the connection string from Azure Portal.

### Step 3: Publish from Visual Studio
1. Right-click project → Publish
2. Select "Azure" → "Azure App Service (Windows)"
3. Create new or select existing App Service
4. Configure connection string in Azure Portal (Configuration → Connection strings)
5. Publish

### Step 4: Run Migrations on Azure
Option A: Add migration runner to `Program.cs` (run on startup)
```csharp
// Already done via DbInitializer which calls context.Database.MigrateAsync()
```

Option B: Use Azure Cloud Shell or local with Azure connection string:
```bash
dotnet ef database update --connection "Server=tcp:yourserver.database.windows.net;Database=SchoolManagementSystem;..."
```

---

## 5. IIS Deployment (Windows Server)

### Step 1: Install .NET 8 Hosting Bundle
Download from: https://dotnet.microsoft.com/download/dotnet/8.0
Install "Hosting Bundle" (includes runtime + ASP.NET Core module).

### Step 2: Publish Application
```bash
dotnet publish -c Release -o C:\inetpub\SMS
```

### Step 3: Create IIS Site
1. Open IIS Manager
2. Add Website: name "SMS", physical path `C:\inetpub\SMS`
3. Application Pool: No Managed Code (important for ASP.NET Core)
4. Bind to port 443 with HTTPS certificate

### Step 4: Configure web.config
The publish output includes `web.config`. Ensure it points to `School_management_System.dll`.

### Step 5: Set Permissions
- Application Pool identity needs read access to the app folder
- Create `uploads` folder with write permissions for student photos

---

## 6. Docker Deployment (Optional)

### Dockerfile
```dockerfile
FROM mcr.microsoft.com/dotnet/aspnet:8.0 AS base
WORKDIR /app
EXPOSE 80
EXPOSE 443

FROM mcr.microsoft.com/dotnet/sdk:8.0 AS build
WORKDIR /src
COPY ["School_management_System/School_management_System.csproj", "School_management_System/"]
RUN dotnet restore "School_management_System/School_management_System.csproj"
COPY . .
WORKDIR "/src/School_management_System"
RUN dotnet build "School_management_System.csproj" -c Release -o /app/build

FROM build AS publish
RUN dotnet publish "School_management_System.csproj" -c Release -o /app/publish

FROM base AS final
WORKDIR /app
COPY --from=publish /app/publish .
ENTRYPOINT ["dotnet", "School_management_System.dll"]
```

### Docker Compose (with SQL Server)
```yaml
version: '3.8'
services:
  web:
    build: .
    ports:
      - "8080:80"
    environment:
      - ConnectionStrings__DefaultConnection=Server=sql;Database=SchoolManagementSystem;User Id=sa;Password=YourStrong@Password;TrustServerCertificate=True
    depends_on:
      - sql

  sql:
    image: mcr.microsoft.com/mssql/server:2022-latest
    environment:
      - ACCEPT_EULA=Y
      - SA_PASSWORD=YourStrong@Password
    volumes:
      - sqldata:/var/opt/mssql

volumes:
  sqldata:
```

---

## 7. Security Checklist for Production

- [ ] Change default admin password
- [ ] Enable HTTPS only (redirect HTTP to HTTPS)
- [ ] Set `SignIn.RequireConfirmedAccount = true` if using email verification
- [ ] Use strong connection string (avoid storing in source control)
- [ ] Enable HSTS (already in Program.cs for non-Development)
- [ ] Restrict CORS if applicable
- [ ] Regularly update packages for security patches

---

## 8. Performance Optimization

- **Connection Pooling**: Enabled by default in EF Core
- **Caching**: Consider Redis for session/dashboard data at scale
- **CDN**: Use for static assets (Bootstrap, jQuery)
- **Database Indexes**: Already configured in Fluent API for key queries
