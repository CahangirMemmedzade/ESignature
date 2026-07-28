# ESignature MVC Application - Complete Implementation

## Overview
A comprehensive e-signature platform built with ASP.NET Core MVC that allows users to create, manage, and digitally sign contracts.

## Project Structure

### Controllers
1. **HomeController** - Dashboard with user authentication check, displays user contracts and templates
2. **AccountController** - Authentication (Login, Registration, Logout)
3. **ContractController** - Contract CRUD operations, status management
4. **TemplateController** - Template viewing and selection
5. **DocumentController** - Document upload and management with hash verification
6. **SignatureController** - Contract signing with multiple signature types

### Views & UI

#### Home Page (`Views/Home/Index.cshtml`)
- Requires user authentication to access
- Hero section with action buttons
- Statistics cards showing contracts and templates count
- Recent contracts table with quick actions
- Responsive Bootstrap-based design

#### Contract Management
- **MyContracts.cshtml** - Card-based list of user contracts with actions
- **Details.cshtml** - Comprehensive contract details page with:
  - Contract information
  - Document management
  - Signatures list
  - Status management
- **Create.cshtml** - Create new contract with template selection
- **Edit.cshtml** - Edit existing contract

#### Template Management
- **Index.cshtml** - Browse all available templates
- **Details.cshtml** - View template details and create contracts from template

#### Document Management
- **View.cshtml** - View document with hash verification
- **Upload.cshtml** - Upload document with file size validation and hash generation

#### Signature Management
- **List.cshtml** - View all signatures for a contract
- **Sign.cshtml** - Sign contract with multiple signature type options:
  - Digital Signature
  - Electronic Signature
  - Biometric Signature

### Features Implemented

#### Authentication & Authorization
- User login/registration required to access home page
- ASP.NET Identity integration
- Secure session management
- Logout functionality

#### Contract Lifecycle
- Draft, Pending, Partially Signed, Fully Signed, Rejected statuses
- Create contracts from templates
- Edit contract details
- View contract history
- Delete contracts

#### Document Management
- Secure file upload with validation
- SHA-256 hash verification
- Supported formats: PDF, DOC, DOCX, TXT
- Maximum file size: 10MB

#### Digital Signing
- Multiple signature types support
- Timestamp recording
- IP address logging
- Signature verification

### Styling & UI/UX

#### Bootstrap Integration
- Bootstrap 5.3.0 CSS framework
- Bootstrap Icons library for consistent iconography
- Custom CSS enhancements in `_Layout.cshtml.css`

#### Design Features
- Responsive grid layout
- Card-based component design
- Status badges with color coding:
  - Green: Fully Signed
  - Yellow: Pending
  - Red: Rejected
  - Gray: Draft
- Hover effects on interactive elements
- Form validation feedback
- Alert styling for information/warnings/errors

#### Color Scheme
- Primary: #0d6efd (Blue)
- Success: #198754 (Green)
- Danger: #dc3545 (Red)
- Warning: #ffc107 (Yellow)
- Info: #0dcaf0 (Cyan)

### Database Models

#### Contract
- ID, Template ID, Created By User ID
- Status (enum)
- Created At timestamp
- Related documents and signatures

#### Document
- ID, Contract ID
- File URL
- SHA-256 Hash

#### Signature
- ID, Contract ID, User ID
- Signature Type
- Timestamp, IP Address

#### Template
- ID
- Category (enum)
- Description
- Schema JSON

### Security Features
- Anti-forgery token validation on forms
- Authorization checks on protected actions
- Password requirements: 
  - Minimum 6 characters
  - At least one digit
  - Email unique requirement
- File upload validation
- Hash-based document verification

### Navigation
- Navbar with brand logo
- User greeting when logged in
- Quick access links to main features
- Logout button for authenticated users

### Error Handling
- Model state validation
- Try-catch blocks for service operations
- User-friendly error messages
- 404 Not Found responses
- Form validation feedback

### Performance Considerations
- Async/await pattern for all service calls
- Dependency injection for services
- Efficient database queries
- Lazy loading where appropriate

## How to Use

1. **Register/Login** - Create account or login with existing credentials
2. **View Dashboard** - See recent contracts and statistics
3. **Create Contract** - Select a template and create new contract
4. **Upload Document** - Upload PDF or Word document with automatic hash generation
5. **Sign Contract** - Choose signature type and digitally sign the contract
6. **Track Status** - Monitor contract progress through its lifecycle

## Technical Stack
- ASP.NET Core MVC (.NET 10)
- C# 14.0
- Entity Framework Core
- Bootstrap 5.3.0
- JavaScript (Vanilla)

## Responsive Design
- Mobile-first approach
- Tablets (768px+)
- Desktop (1024px+)
- Fluid containers
- Responsive typography
