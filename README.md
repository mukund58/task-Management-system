# Mini Project & Task Management System

## Screenshots

<img width="1908" height="1058" alt="image" src="https://github.com/user-attachments/assets/27f2987a-0668-45cf-ad24-c5ba59aca8c0" />

<img width="1908" height="1058" alt="image" src="https://github.com/user-attachments/assets/27ae1e22-9834-4fb6-8a91-ad00f2c3d9e3" />

<img width="1908" height="1058" alt="image" src="https://github.com/user-attachments/assets/7993c43d-b065-451f-a411-30604049f636" />


## Demo Video
https://github.com/user-attachments/assets/cd6f5a58-36e3-44a8-aca9-f9729c6c762f

## Task checklist


## Implemented features

### Frontend

- Register an account and sign in; successful registration returns to the sign-in form.
- View projects in a dashboard, create projects in a modal, and open a project to see its tasks.
- Add tasks with an assignee and priority, change task status, filter by status, and delete tasks.
- Show loading and error states while communicating with the API.
- Keep the JWT in a Secure, HttpOnly, SameSite=Strict cookie and sign out when needed.

### Backend

- ASP.NET Core Minimal API endpoints for registration, login, projects, and tasks.
- Require JWT cookie authentication for project and task endpoints; passwords are hashed and tokens expire after 10 minutes.
- Set and clear the authentication cookie through login and logout endpoints; the frontend checks the current session on load.
- Give each project an owner; users can only list or access their own projects and tasks.
- Store projects, users, and tasks in PostgreSQL with EF Core and migrations.
- Validate requests, support task pagination and title search, and handle API exceptions.
- Soft-delete tasks so deleted items are excluded from normal queries.
- Cache project listings for five minutes in Redis; Development uses in-memory caching if Redis is not configured.

### Frontend/backend integration

- The React frontend sends project, task, and authentication requests to the ASP.NET Core API through the `/api` proxy, including cookies.
- Task creation, status changes, and deletion are reflected in the project view.
- Each signed-in account sees only projects and tasks created under that account.

The project ownership migration removes existing unowned demo projects and their tasks before requiring an owner for each project.

I have used featured based folder architecture
## Backend structure

```text
backend/
├── Data/
│   ├── AppDbContext.cs
│   ├── AppDbContextFactory.cs
│   ├── DatabaseConnectionString.cs
│   ├── DotEnvConfiguration.cs
│   └── JwtSettings.cs
├── Features/
│   ├── Auth/
│   │   ├── DTOs/AuthDtos.cs
│   │   ├── Endpoints/AuthEndpoints.cs
│   │   ├── Entities/UserAccount.cs
│   │   └── Services/AuthService.cs
│   ├── Projects/
│   │   ├── DTOs/
│   │   │   └── ProjectDtos.cs
│   │   ├── Endpoints/
│   │   │   └── ProjectEndpoints.cs
│   │   ├── Entities/
│   │   │   └── Project.cs
│   │   └── Services/
│   │       ├── ProjectListCache.cs
│   │       └── ProjectService.cs
│   ├── Tasks/
│   │   ├── DTOs/
│   │   │   └── TaskDtos.cs
│   │   ├── Endpoints/
│   │   │   └── TaskEndpoints.cs
│   │   ├── Entities/
│   │   │   └── TaskItem.cs
│   │   └── Services/
│   │       └── TaskService.cs
│   ├── AuthenticatedUser.cs
│   └── RequestValidation.cs
├── Middleware/
├── Migrations/
│   ├── *_projectAndTask.cs
│   └── AppDbContextModelSnapshot.cs
├── Program.cs
└── appsettings.json
```

## Frontend structure

```
frontend/
├── src/
│   ├── app/
│   │   └── App.jsx
│   ├── features/
│   │   ├── auth/
│   │   │   ├── authService.js
│   │   │   └── pages/AuthPage.jsx
│   │   ├── projects/
│   │   │   ├── components/
│   │   │   │   ├── ProjectCard.jsx
│   │   │   │   ├── ProjectForm.jsx
│   │   │   ├── pages/
│   │   │   │   └── ProjectsPage.jsx
│   │   │   └── projectService.js
│   │   └── tasks/
│   │       ├── components/
│   │       │   ├── TaskForm.jsx
│   │       │   ├── TaskList.jsx
│   │       │   └── TaskFilters.jsx
│   │       ├── pages/
│   │       │   └── TasksPage.jsx
│   │       └── taskService.js
│   ├── services/
│   │   └── api.js
│   ├── styles/
│   │   └── index.css
│   └── main.jsx
├── index.html
├── package.json
└── vite.config.js
```
