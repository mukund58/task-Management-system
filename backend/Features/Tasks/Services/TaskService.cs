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
        int? projectId)
    {
        var query = db.Tasks.AsQueryable();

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

    public async Task<TaskResponseDto?> CreateAsync(CreateTaskDto input)
    {
        if (!await db.Projects.AnyAsync(project => project.Id == input.ProjectId))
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
        await projectListCache.InvalidateAsync();

        return ToResponse(task);
    }

    public async Task<TaskResponseDto?> UpdateAsync(int id, UpdateTaskDto input)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(item => item.Id == id);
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

    public async Task<bool> DeleteAsync(int id)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(item => item.Id == id);
        if (task is null)
        {
            return false;
        }

        task.IsDeleted = true;
        await db.SaveChangesAsync();
        await projectListCache.InvalidateAsync();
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
