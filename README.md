
# Employee Management Blazor

## Overview

Employee Management Blazor is an ASP.NET Core Blazor application developed to manage employee information through an interactive web interface.

The application follows a layered architecture and communicates with a separately deployed Employee Management Web API for employee data operations.

Microsoft Entra ID is used for user authentication, while Azure services provide secure configuration management and application hosting.

## Technologies Used

| Technology | Purpose |
|---|---|
| ASP.NET Core Blazor | Frontend web application |
| C# | Programming language |
| .NET 10 | Application framework |
| Blazor Interactive Server | Interactive UI |
| ASP.NET Core | Web application hosting |
| Microsoft Entra ID | User authentication |
| Microsoft Identity Web | Authentication and token acquisition |
| HttpClient | API communication |
| Azure SQL Database | Employee data storage |
| Azure Key Vault | Secure secrets management |
| Azure App Service | Application hosting |
| Managed Identity | Secure Azure resource access |
| Git & GitHub | Source control |

## Architecture

The application follows a layered architecture.

```text
EmployeeManagementBlazor
│
├── EmployeeManagementBlazor.Web
│   ├── Components
│   │   ├── Pages
│   │   ├── Layout
│   │   └── Shared
│   ├── Services
│   ├── Program.cs
│   └── appsettings.json
│
├── EmployeeManagementBlazor.Business
│   ├── Interfaces
│   └── Services
│
└── EmployeeManagementBlazor.DataAccess
    ├── Interfaces
    └── Services
```

### Layer Responsibilities

**1. Web Layer**
- Provides the user interface using Blazor.
- Handles user interactions.
- Implements Microsoft Entra ID authentication.
- Acquires access tokens for downstream API calls.
- Communicates with the Employee Management API.

**2. Business Layer**
- Contains application business logic.
- Implements business services.
- Coordinates application operations.

**3. Data Access Layer**
- Contains data access abstractions and supporting services.
- Supports communication and data-related operations.

## Application Features

The application provides the following employee management functionality:

- Employee Dashboard
- View Employee Details
- Add New Employee
- Edit Employee Information
- Delete Employee Records
- Microsoft Entra ID Login
- Secure Logout
- Authenticated API Integration

### Employee Information

Each employee record contains:

- EmployeeId
- Name
- Email
- Department
- Skills

## API Integration

The Blazor application consumes the separately developed EmployeeManagementAPI.

The API handles employee-related CRUD operations and database communication.

### API Endpoints

| HTTP Method | Endpoint | Description |
|---|---|---|
| GET | /api/employees | Retrieve all employees |
| POST | /api/employees | Add a new employee |
| PUT | /api/employees/{id} | Update employee details |
| PATCH | /api/employees/{id} | Partially update employee details |
| DELETE | /api/employees/{id} | Delete an employee |

### API Communication Flow

1. The user signs in to the Blazor application.
2. The application authenticates the user through Microsoft Entra ID.
3. The application acquires an access token for the Employee Management API.
4. HttpClient sends API requests with the Bearer token.
5. The API validates the JWT access token.
6. The API processes the request and communicates with Azure SQL Database.
7. The API response is returned to the Blazor application.
8. The Blazor UI displays the employee information.

### API Configuration

The API base URL is configured using:

```json
{
  "EmployeeApi": {
    "BaseUrl": "https://localhost:7039/"
  }
}
```

For Azure deployment, the production API base URL is configured in the App Service application settings.

Production API:

https://employeemanagement-api-esajbzg2dwgdhpcq.centralindia-01.azurewebsites.net/

## Authentication and Authorization

Microsoft Entra ID is integrated using Microsoft Identity Web.

The application uses OpenID Connect for user sign-in and OAuth 2.0 delegated permissions for calling the downstream API.

### Authentication Implementation

- Microsoft Entra ID App Registration
- OpenID Connect authentication
- Microsoft Identity Web
- Delegated API permissions
- Access token acquisition
- In-memory token caching
- Authenticated API requests
- Login and Logout functionality

### Authentication Flow

1. The user accesses the Blazor application.
2. The application redirects unauthenticated users to Microsoft Entra ID.
3. The user signs in with their organizational account.
4. Microsoft Entra ID authenticates the user and redirects back to the application.
5. The application acquires an API access token.
6. The token is included in subsequent API requests.
7. The Employee Management API validates the token before processing protected requests.

### API Permission

The application uses the following delegated permission scope:

```text
api://4d33a777-b508-4b4e-9e88-84ce1eeb0b25/access_as_user
```

The required Microsoft Graph User.Read permission is also configured for user sign-in.

## Azure Integration

The application is deployed using Microsoft Azure services.

### Azure Services Used

| Azure Service | Purpose |
|---|---|
| Azure App Service | Hosts the Blazor application |
| Microsoft Entra ID | User authentication |
| Azure Key Vault | Secure storage of application secrets |
| Managed Identity | Secure access to Key Vault |
| Employee Management API | Backend application integration |
| Azure SQL Database | Employee data storage through the API |

### Azure Key Vault

Azure Key Vault is used to securely manage sensitive application configuration.

The Blazor application uses the existing Key Vault:

`employee-management-kv`

Sensitive configuration includes:

- Azure Entra ID client secret
- Other sensitive application configuration values, where required

The Azure App Service uses a system-assigned Managed Identity to access Key Vault.

This avoids storing sensitive credentials directly in source code.

### Managed Identity

System-assigned Managed Identity is enabled for the Blazor Azure App Service.

It provides an identity for the application to authenticate with supported Azure services without maintaining credentials in application code.

The identity is granted the required Key Vault permissions through Azure RBAC.

## Azure Deployment

The Blazor application is deployed to Azure App Service.

**Production Application URL:**

https://employeemanagementblazor-cgh3awcmcegsadck.centralindia-01.azurewebsites.net/

### Deployment Configuration

- Hosting platform: Azure App Service
- Authentication provider: Microsoft Entra ID
- Backend: EmployeeManagementAPI
- Secrets management: Azure Key Vault
- Identity: System-assigned Managed Identity
- Region: Central India

### Redirect URI Configuration

The following redirect URIs are configured in the Microsoft Entra ID App Registration:

**Local Development:**

```text
https://localhost:7280/signin-oidc
```

**Azure Deployment:**

```text
https://employeemanagementblazor-cgh3awcmcegsadck.centralindia-01.azurewebsites.net/signin-oidc
```

## Running the Application Locally

### Prerequisites

- Visual Studio
- .NET 10 SDK
- EmployeeManagementAPI project
- Microsoft Entra ID App Registration
- SQL Server (if running the API locally)
- Git

### Steps

**1. Clone the repository**

```bash
git clone <repository-url>
```

**2. Open the solution**

Open `EmployeeManagementBlazor.sln` in Visual Studio.

**3. Configure Microsoft Entra ID**

Configure the required AzureAd settings in your local configuration.

Do not commit client secrets or other sensitive credentials to GitHub.

**4. Configure API Base URL**

Update the `EmployeeApi:BaseUrl` setting to point to the running API.

For local development:

```text
https://localhost:7039/
```

**5. Run the application**

Set `EmployeeManagementBlazor.Web` as the startup project.

Run the application using Visual Studio.

**6. Sign in**

Use the configured Microsoft Entra ID account to sign in.

**7. Test Employee Management**

Verify the following operations:

- View employees
- Add employees
- Edit employee details
- Delete employees
- Logout

## Security Best Practices

- Use Microsoft Entra ID for authentication.
- Use delegated permissions for downstream API access.
- Never hardcode client secrets in source code.
- Store sensitive configuration in Azure Key Vault.
- Use Managed Identity for Azure resource authentication.
- Keep local and production configurations separate.
- Configure valid redirect URIs in Entra ID.
- Protect API endpoints using JWT Bearer authentication.
- Avoid committing sensitive configuration files to GitHub.

## Related Project

**EmployeeManagementAPI**

The Employee Management API is a separate ASP.NET Core Web API project responsible for employee data operations.

It uses:

- ASP.NET Core Web API
- Entity Framework Core
- Azure SQL Database
- Microsoft Entra ID
- JWT Bearer Authentication
- Azure Key Vault
- Managed Identity
- Azure App Service

The Blazor application acts as the frontend and consumes the API through authenticated HTTP requests.

## Future Enhancements

- Implement role-based authorization.
- Add unit and integration tests.
- Improve application logging and monitoring.
- Introduce centralized exception handling.
- Implement automated CI/CD pipelines.
- Enhance dashboard reporting.
- Improve application responsiveness and UI experience.

---

## Project Status

The application has been successfully deployed to Azure.

### Implemented and Verified

- Blazor Interactive Server application.
- Layered architecture.
- Employee CRUD functionality.
- Employee Management API integration.
- Microsoft Entra ID authentication.
- OpenID Connect sign-in.
- OAuth 2.0 delegated permissions.
- API access token acquisition.
- JWT Bearer token-based API communication.
- Login and Logout functionality.
- Azure App Service deployment.
- Azure Key Vault integration.
- System-assigned Managed Identity.
- Secure application configuration.
- Blazor-to-API integration.

---

**Project:** Employee Management Blazor

**Hosting:** Microsoft Azure App Service

**Authentication:** Microsoft Entra ID

**Backend:** EmployeeManagementAPI

**Secrets Management:** Azure Key Vault

**Cloud Identity:** Managed Identity
