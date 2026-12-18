using Microsoft.EntityFrameworkCore;
using TaskManagement.Data;
using TaskManagement.Features.Projects.DTOs;
using TaskManagement.Features.Projects.Entities;
using TaskManagement.Features.Tasks.DTOs;

namespace TaskManagement.Features.Projects.Services;

public class ProjectService(AppDbContext db, ProjectListCache projectListCache)
{
    public async Task<List<ProjectSummaryDto>> GetAllAsync(int ownerId)
    {
        var cachedProjects = await projectListCache.GetAsync(ownerId);
        if (cachedProjects is not null)
        {
            return cachedProjects;
        }

        var projects = await db.Projects
            .Where(project => project.OwnerId == ownerId)
            .OrderBy(project => project.Name)
            .Select(project => new ProjectSummaryDto(
                project.Id,
                project.Name,
                project.Description,
                project.StartDate,
                project.Tasks.Count))
            .ToListAsync();

        await projectListCache.SetAsync(ownerId, projects);
        return projects;
    }

    public async Task<ProjectDetailsDto?> GetByIdAsync(int id, int ownerId)
    {
        var project = await db.Projects
            .Include(item => item.Tasks)
            .FirstOrDefaultAsync(item => item.Id == id && item.OwnerId == ownerId);

        if (project is null)
        {
            return null;
        }

        var tasks = project.Tasks
            .OrderByDescending(task => task.CreatedAt)
            .Select(task => new TaskResponseDto(
                task.Id,
                task.ProjectId,
                task.Title,
                task.AssignedTo,
                task.Priority,
                task.Status,
                task.CreatedAt))
            .ToList();

        return new ProjectDetailsDto(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            tasks);
    }

    public async Task<ProjectSummaryDto> CreateAsync(CreateProjectDto input, int ownerId)
    {
        var project = new Project
        {
            Name = input.Name.Trim(),
            Description = input.Description.Trim(),
            StartDate = input.StartDate!.Value,
            OwnerId = ownerId
        };

        db.Projects.Add(project);
        await db.SaveChangesAsync();
        await projectListCache.InvalidateAsync(ownerId);

        return new ProjectSummaryDto(
            project.Id,
            project.Name,
            project.Description,
            project.StartDate,
            0);
    }
}
