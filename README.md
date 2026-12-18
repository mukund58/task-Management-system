# Mini Project & Task Management System

## Screenshots

<img width="1908" height="1058" alt="image" src="https://github.com/user-attachments/assets/27f2987a-0668-45cf-ad24-c5ba59aca8c0" />

<img width="1908" height="1058" alt="image" src="https://github.com/user-attachments/assets/27ae1e22-9834-4fb6-8a91-ad00f2c3d9e3" />

<img width="1908" height="1058" alt="image" src="https://github.com/user-attachments/assets/7993c43d-b065-451f-a411-30604049f636" />

## Task checklist

I used featured based folder architecture  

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
