# Task Management System
 
A full-stack task management application built with **ASP.NET Core Web API**, **React**, and **SQL Server**. It helps users collaborate through teams, manage projects, assign tasks, and track progress.
 
## Features
 
- User registration and authentication using JWT.
- Create and manage teams.
- Send and manage friend requests.
- Invite friends to join teams.
- Accept or decline team invitations.
- Create and manage projects within teams.
- Create, assign, and manage tasks.
- Track task statuses and progress.
- Add comments to tasks.
 
## Tech Stack
 
### Backend
 
![Backend](https://skillicons.dev/icons?i=cs,dotnet,mssql)
 
![Entity Framework Core](https://img.shields.io/badge/Entity%20Framework%20Core-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)
 
### Frontend
 
![Frontend](https://skillicons.dev/icons?i=react,js,bootstrap)
 
![Axios](https://img.shields.io/badge/Axios-5A29E4?style=for-the-badge&logo=axios&logoColor=white)
 
### Tools
 
![Tools](https://skillicons.dev/icons?i=git,github)
 
## Architecture
 
The backend follows a **three-layer architecture**:
 
- **API Layer:** Handles HTTP requests and responses.
- **Business Logic Layer (TMS.BLL):** Contains business logic, services, and DTOs.
- **Data Access Layer (TMS.DAL):** Handles database operations using Entity Framework Core.
 
The frontend is built with React and communicates with the backend through RESTful APIs.
 
## Getting Started
 
### Prerequisites
 
Make sure you have the following installed:
 
- [.NET 8 SDK](https://dotnet.microsoft.com/download/dotnet/8.0)
- [Node.js and npm](https://nodejs.org/)
- SQL Server
 
### 1. Clone the Repository
 
```bash
git clone https://github.com/qusai20021341/TaskManagmentSystemAPI.git
cd TaskManagmentSystemAPI
```
 
### 2. Run the Backend
 
Navigate to the API project:
 
```bash
cd backend/TaskManagmentSystemAPI/TaskManagmentSystemAPI
```
 
Restore dependencies:
 
```bash
dotnet restore
```
 
Configure your SQL Server connection string and JWT settings using your local configuration or .NET User Secrets.
 
Run the API:
 
```bash
dotnet run
```
 
### 3. Run the Frontend
 
Open another terminal and navigate to the frontend directory:
 
```bash
cd frontend
```
 
Install dependencies:
 
```bash
npm install
```
 
Configure the backend API base URL in the frontend configuration.
 
Start the development server:
 
```bash
npm run dev
```
 
## Screenshots
 
### Authentication
 
![Login Page](screenshots/Login%20Page.png)
 
### Team Management
 
![Teams Page](screenshots/Teams%20Page.png)
 
![Team Page](screenshots/Team%20Page.png)
 
### Team Invitations
 
![Invite Member](screenshots/Invite%20member%20feature.png)
 
![Team Invitations](screenshots/Team%20Invitations%20Page.png)
 
### Task Management
 
![Tasks Page](screenshots/Tasks%20Page.png)
 
![Create Task](screenshots/Add%20New%20Task%20Feature.png)
 
