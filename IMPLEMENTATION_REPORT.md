# EduSphereDB – Implementation Report

## 1. Project Overview

EduSphereDB is a full-stack school management web application developed using ASP.NET Core Web API, Entity Framework Core Database First, SQL Server and React.

The application provides secure authentication, role-based authorization, course management and separate dashboards for teachers and students.

## 2. Development Environment

| Component | Technology |
|---|---|
| IDE | Visual Studio Community 2022 |
| Backend | ASP.NET Core Web API |
| Data Access | Entity Framework Core Database First |
| Database | Microsoft SQL Server |
| Database Server | localhost |
| Database Name | EduSphereDB3 |
| Frontend | React |
| Authentication | JWT |
| Email Service | SMTP |
| Backend Testing | xUnit and Moq |
| Frontend Testing | Jest |
| API Testing | Swagger |
| Hosting | IIS Express |
| Version Control | Git and GitHub |

## 3. Database First Implementation

The database schema was created in SQL Server before generating the Entity Framework models.

The Scaffold-DbContext command was used to generate entity classes and the AppDb context from the existing database.

The database connection was configured through application settings and .NET User Secrets.

The database server configuration was subsequently updated to localhost while retaining the database name EduSphereDB3.

## 4. Backend Implementation

The backend provides RESTful APIs for authentication and course management.

Implemented functionality includes:

- User registration and login.
- Secure password hashing.
- JWT token generation and validation.
- Role-based authorization.
- Course creation, retrieval, modification and deletion.
- Input validation and exception handling.
- SMTP-based password recovery.
- OTP validation and password reset.
- Prevention of current password reuse during password reset.

## 5. Frontend Implementation

The frontend was developed using React with an Emerald and Mint visual theme.

Implemented features include:

- Glassmorphism authentication interface.
- Separate teacher and student dashboards.
- Light and dark modes.
- Collapsible sidebar.
- Independent sidebar and content scrolling.
- Responsive layout.
- Course card and table views.
- Advanced course search and filtering.
- Dashboard analytics.
- Course bookmarks.
- Academic calendar.
- Profile and settings pages.
- CSV export.
- Toast notifications.
- Confirmation dialogs.
- Loading indicators.

## 6. Authentication and Security

JWT authentication is used to protect API endpoints.

Teachers have course management permissions, while students have read-only course access.

Passwords are stored as hashes rather than plain text.

Sensitive configuration, including JWT signing keys and SMTP credentials, is maintained using .NET User Secrets.

## 7. Backend Unit Testing

Backend unit testing was performed using xUnit and Moq.

| Metric | Result |
|---|---|
| Total test cases | 16 |
| Passed | 16 |
| Failed | 0 |
| Skipped | 0 |
| Success rate | 100% |
| Execution duration | 2.8 seconds |
| Status | Passed |

All executed backend unit tests passed successfully.

## 8. Frontend Unit Testing

Frontend unit testing was performed using Jest.

The testing process included frontend functionality and code coverage analysis.

The following coverage metrics were evaluated:

- Statement coverage.
- Branch coverage.
- Function coverage.
- Line coverage.

Status: Completed as reported during implementation.

## 9. API Testing

Swagger was used to test the REST API endpoints.

The testing process covered authentication, course CRUD operations, JWT authorization, role-based access and password recovery.

Status: Completed as reported during implementation.

## 10. Bug Fixes and Regression Testing

| Identified Issue | Corrective Action |
|---|---|
| Sidebar scrolling affected main content | Independent scrolling implemented |
| Current password accepted during reset | Password reuse validation added |
| Duplicate form submissions | Submission handling improved |
| Navigation issues | Frontend navigation corrected |
| Session handling issues | Authentication handling improved |
| DLL locking during build | IIS Express stopped before rebuilding |
| Database server configuration changed | Connection string updated to localhost |

## 11. Deployment

The application was configured to run locally using IIS Express.

The React production build is generated and copied into the ASP.NET Core wwwroot directory.

The application uses SQL Server for persistent data storage.

A Release build and publish process prepares the application for deployment.

## 12. Source Control Management

Git and GitHub were used for version control throughout development.

Development was organized into implementation phases covering project configuration, database scaffolding, authentication, frontend development, testing and documentation.

The final implementation is prepared for integration into the main branch.

## 13. Implementation Status

| Phase | Description | Status |
|---|---|---|
| Phase 1 | Development environment and Git setup | Completed |
| Phase 2 | Database First implementation | Completed |
| Phase 3 | Authentication and frontend integration | Completed |
| Phase 4 | Backend unit testing | Passed |
| Phase 5 | Frontend unit testing | Completed |
| Phase 6 | Swagger API testing | Completed |
| Phase 7 | Documentation and deployment preparation | In progress |

## 14. Conclusion

EduSphereDB demonstrates the implementation of a full-stack web application using the Entity Framework Core Database First approach.

The application integrates SQL Server, ASP.NET Core Web API, React, JWT authentication, SMTP password recovery and automated testing.

All 16 executed backend unit tests passed successfully. The project is prepared for final deployment verification and submission.