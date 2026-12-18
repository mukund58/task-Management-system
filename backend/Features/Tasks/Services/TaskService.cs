using Microsoft.EntityFrameworkCore;
using TaskManagement.Data;
using TaskManagement.Features.Projects.Services;
using TaskManagement.Features.Tasks.DTOs;
using TaskManagement.Features.Tasks.Entities;

namespace TaskManagement.Features.Tasks.Services;

public class TaskService(AppDbContext db, ProjectListCache projectListCache)
{
    public async Task<PagedTasksDto> GetAllAsync(
        int page,
        int pageSize,
        string? search,
        string? status,
        int? projectId,
        int ownerId)
    {
        var query = db.Tasks.Where(task => task.Project.OwnerId == ownerId);

        if (projectId.HasValue)
        {
            query = query.Where(task => task.ProjectId == projectId.Value);
        }

        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(task => EF.Functions.ILike(task.Title, $"%{search.Trim()}%"));
        }

        if (!string.IsNullOrWhiteSpace(status))
        {
            query = query.Where(task => task.Status == status);
        }

        var totalCount = await query.CountAsync();
        var items = await query
            .OrderByDescending(task => task.CreatedAt)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .Select(task => new TaskResponseDto(
                task.Id,
                task.ProjectId,
                task.Title,
                task.AssignedTo,
                task.Priority,
                task.Status,
                task.CreatedAt))
            .ToListAsync();

        return new PagedTasksDto(items, page, pageSize, totalCount);
    }

    public async Task<TaskResponseDto?> CreateAsync(CreateTaskDto input, int ownerId)
    {
        if (!await db.Projects.AnyAsync(project =>
            project.Id == input.ProjectId && project.OwnerId == ownerId))
        {
            return null;
        }

        var task = new TaskItem
        {
            ProjectId = input.ProjectId,
            Title = input.Title.Trim(),
            AssignedTo = input.AssignedTo.Trim(),
            Priority = input.Priority,
            Status = input.Status
        };

        db.Tasks.Add(task);
        await db.SaveChangesAsync();
        await projectListCache.InvalidateAsync(ownerId);

        return ToResponse(task);
    }

    public async Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto input, int ownerId)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(item =>
            item.Id == id && item.Project.OwnerId == ownerId);
        if (task is null)
        {
            return null;
        }

        task.Title = input.Title.Trim();
        task.AssignedTo = input.AssignedTo.Trim();
        task.Priority = input.Priority;
        task.Status = input.Status;

        await db.SaveChangesAsync();
        return ToResponse(task);
    }

    public async Task<bool> DeleteAsync(int id, int ownerId)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(item =>
            item.Id == id && item.Project.OwnerId == ownerId);
        if (task is null)
        {
            return false;
        }

        task.IsDeleted = true;
        await db.SaveChangesAsync();
        await projectListCache.InvalidateAsync(ownerId);
        return true;
    }

    private static TaskResponseDto ToResponse(TaskItem task)
    {
        return new TaskResponseDto(
            task.Id,
            task.ProjectId,
            task.Title,
            task.AssignedTo,
            task.Priority,
            task.Status,
            task.CreatedAt);
    }
}
