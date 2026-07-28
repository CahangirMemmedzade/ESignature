# Configuration & Setup Guide

## Prerequisites
- .NET 10 SDK
- SQL Server or SQL Server Express
- Visual Studio 2022 or later

## Application Setup

### 1. Database Configuration
Update `appsettings.json` with your SQL Server connection string:
```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=YOUR_SERVER;Database=ESignature;User Id=sa;Password=YOUR_PASSWORD;"
  }
}
```

### 2. Database Migration
```bash
cd ESignature.DAL
dotnet ef database update
```

### 3. Authentication Setup
The application uses ASP.NET Identity with the following configuration:
- Password requires at least 1 digit
- Minimum password length: 6 characters
- Email must be unique
- No uppercase requirement for simplicity

### 4. File Upload Configuration
- Create `wwwroot/uploads/documents` folder for file storage
- Ensure the IIS application pool has write permissions to this folder
- Maximum file size: 10MB (configurable in DocumentController)

### 5. Project Configuration
The application is configured in `Program.cs`:
- DbContext: ESignatureDbContext
- Authentication: ASP.NET Identity with AppUser and AppRole
- Services: Dependency injection for all services
- AutoMapper: For DTO mapping

## Running the Application

### Development
```bash
cd ESignature.MVC
dotnet run
```
Application will run on `https://localhost:5001`

### Production
```bash
dotnet publish -c Release
```

## User Flow

### New User
1. Navigate to application
2. Click "Qeydiyyat" (Register)
3. Provide registration details (FIN/VÖEN, email, password, etc.)
4. Login with credentials
5. Access dashboard

### Existing User
1. Navigate to application
2. Click "Daxil ol" (Login)
3. Provide login credentials
4. Access dashboard

### Contract Workflow
1. Click "Yeni Müqavilə" (New Contract)
2. Select a template
3. Create contract
4. Upload document
5. Sign contract with chosen method
6. View signatures and track status

## File Structure

```
ESignature.MVC/
├── Controllers/
│   ├── HomeController.cs
│   ├── AccountController.cs
│   ├── ContractController.cs
│   ├── TemplateController.cs
│   ├── DocumentController.cs
│   └── SignatureController.cs
├── Views/
│   ├── Home/
│   │   ├── Index.cshtml
│   │   └── Privacy.cshtml
│   ├── Account/
│   │   ├── Login.cshtml
│   │   ├── SignIn.cshtml
│   │   └── AccessDenied.cshtml
│   ├── Contract/
│   │   ├── MyContracts.cshtml
│   │   ├── Details.cshtml
│   │   ├── Create.cshtml
│   │   └── Edit.cshtml
│   ├── Template/
│   │   ├── Index.cshtml
│   │   └── Details.cshtml
│   ├── Document/
│   │   ├── View.cshtml
│   │   └── Upload.cshtml
│   ├── Signature/
│   │   ├── List.cshtml
│   │   └── Sign.cshtml
│   └── Shared/
│       ├── _Layout.cshtml
│       ├── _Layout.cshtml.css
│       ├── _LoginPartial.cshtml
│       └── _ValidationScriptsPartial.cshtml
├── Models/
│   └── ErrorViewModel.cs
├── Program.cs
├── appsettings.json
└── wwwroot/
    ├── css/
    │   └── site.css
    └── uploads/
        └── documents/ (auto-created)
```

## Important Notes

### Authentication
- The application requires users to log in before accessing the home page
- Session management is handled by ASP.NET Identity
- Anti-forgery tokens are used on all POST operations

### File Uploads
- Files are stored in `wwwroot/uploads/documents/`
- Each file is renamed with a GUID to prevent conflicts
- SHA-256 hash is calculated for integrity verification
- Only authenticated users can upload files

### Locale
- Application is in Azerbaijani language
- All UI text and buttons are in Azerbaijani
- Date format: DD.MM.YYYY

### Enum Values
- **ContractStatus**: Draft, Pending, PartiallySigned, FullySigned, Rejected
- **TemplateCategory**: Defined in DAL Entities
- **SignatureType**: Digital, Electronic, Biometric

## Troubleshooting

### Database Connection Issues
- Verify SQL Server is running
- Check connection string in appsettings.json
- Ensure database exists or allow EF to create it

### File Upload Issues
- Check folder permissions on `wwwroot/uploads/documents/`
- Verify file size is under 10MB
- Ensure file format is supported (PDF, DOC, DOCX, TXT)

### Authentication Issues
- Clear browser cookies
- Ensure Identity tables are created in database
- Check User Manager and SignIn Manager configuration

### View Rendering Issues
- Clear browser cache
- Rebuild solution
- Ensure all partial views are present in `Views/Shared/`

## Future Enhancements
- Email notifications for contract status changes
- Advanced search and filtering
- Signature certificates
- Audit trail logging
- Two-factor authentication
- File preview functionality
- Batch contract operations
