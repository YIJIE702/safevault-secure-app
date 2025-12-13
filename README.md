# SafeVault - Secure Web Application

---

## 🧭 **Overview**

SafeVault is a secure ASP.NET Core Web Application designed to safely manage sensitive user data, including credentials and financial records. This project demonstrates modern secure coding practices and testing principles using Microsoft Copilot for AI-assisted development.  
The application showcases:

- Input validation to prevent XSS and SQL injection attacks  
- Secure database access using parameterized queries  
- Authentication and role-based authorization (RBAC)  
- Unit testing for security vulnerabilities  
- AI-assisted debugging and code optimization  

This project was developed as part of a learning exercise in secure software engineering, secure coding practices, and automated security testing.

---

## ⚙️ **Features**

### 🧩 **Core Features**
- ASP.NET Core 8.0 web application with modular architecture  
- Input validation for user data (username, email, password)  
- Secure database operations using **Entity Framework Core InMemory** with parameterized queries  
- User authentication using hashed passwords (BCrypt)  
- Role-based authorization (Admin/User)  
- Admin Dashboard endpoint restricted to admin users  

---

### 🚀 **Advanced Features**
- XSS prevention via input sanitization (HTML encoding)  
- Security testing using NUnit for SQL injection and XSS attempts  
- Clean separation of services, controllers, and models  
- AI-assisted coding and debugging using Microsoft Copilot for security improvements  
- In-memory database to simplify testing and rapid development  

---

## 📊 **Security & Validation**

- Input sanitization ensures no malicious scripts or SQL commands are executed  
- Parameterized queries prevent SQL injection attacks  
- Role-based authorization ensures sensitive features are only accessible to authorized users  
- Unit tests simulate attack scenarios to verify the application is resilient against vulnerabilities  
- AI-assisted debugging helped identify and fix subtle security issues  

---

## 🚀 **Future Enhancements**
- Integrate a persistent database (SQL Server/PostgreSQL)
- Expand RBAC to support more granular roles
- Implement distributed caching for performance
- Add audit logging for security events
- Add a secure frontend using Blazor or React
- Implement multi-factor authentication (MFA)

---

## 📜 **License**
This project is for educational purposes under Coursera Microsoft Full Stack Developer assignment. You may modify and use this project for learning, but proper credit to the author is appreciated.
