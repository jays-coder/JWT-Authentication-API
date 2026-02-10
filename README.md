🔐 JWT Authentication API – ASP.NET Core
📌 Project Overview

This project is a secure Authentication & Authorization Web API built using ASP.NET Core and JWT (JSON Web Token). It provides user registration, login, and protected API access using token-based authentication.

The system ensures secure communication between client and server by validating JWT tokens for authorized users.

🚀 Features

✅ User Registration
✅ User Login Authentication
✅ JWT Token Generation
✅ Secure API Endpoints
✅ Password Hashing
✅ Role-based Authorization (Optional / Extendable)
✅ Entity Framework Core Integration
✅ SQL Server Database Support

🛠️ Tech Stack

ASP.NET Core Web API

Entity Framework Core

SQL Server

JWT Authentication

C#

REST API

Swagger / Postman (Testing)

📂 Project Architecture
The project follows Layered Architecture: Controllers → Services → Data Access → Database

🔑 Authentication Flow

User registers account

User logs in with credentials

System generates JWT Token

Token is used to access protected APIs

Token validation ensures secure access

📸 API Endpoints
🔹 Register User
POST /api/auth/register

🔹 Login User
POST /api/auth/login

🔹 Email Verification
GET /api/auth/verify

🔹 Protected API Example
GET /api/product
(Requires JWT Token)

⚙️ Setup Instructions
Step 1 – Clone Repository
git clone https://github.com/jays-coder/JWT-Authentication-API.git

Step 2 – Configure Database

Update connection string inside:

appsettings.json


Example:

"ConnectionStrings": {
  "DefaultConnection": "Your SQL Server Connection String"
}

Step 3 – Run Migration
Add-Migration InitialCreate
Update-Database

Step 4 – Run Project
dotnet run

Step 5 – Test APIs

Use:

Swagger UI

Postman

🔒 Security Implementation

Password hashing using secure encryption

JWT Token expiry handling

Authorization middleware

Secure API access validation

📈 Future Enhancements

Refresh Token Implementation

Role & Permission Management

Email Service Integration

Angular / React Frontend Integration

Logging & Monitoring

👨‍💻 Author

Mrityunjay Kumar Singh
.NET Developer | ASP.NET Core | SQL Server | Full Stack Developer

🔗 LinkedIn:
https://www.linkedin.com/in/mrityunjay-kumar-singh-14a434203/

⭐ Support

If you like this project, please ⭐ star the repository.
