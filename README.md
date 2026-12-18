# Mini Project & Task Management System


## Task checklist

I used featured based architecture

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
