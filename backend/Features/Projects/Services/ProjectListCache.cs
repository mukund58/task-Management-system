using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using TaskManagement.Features.Projects.DTOs;

namespace TaskManagement.Features.Projects.Services;

public class ProjectListCache(IDistributedCache cache)
{
    private static string CacheKey(int userId) => $"projects:list:v1:{userId}";

    public async Task<List<ProjectSummaryDto>?> GetAsync(int userId)
    {
        var cached = await cache.GetStringAsync(CacheKey(userId));
        return cached is null
            ? null
            : JsonSerializer.Deserialize<List<ProjectSummaryDto>>(cached)
                ?? throw new InvalidDataException("The cached project list is invalid.");
    }

    public Task SetAsync(int userId, List<ProjectSummaryDto> projects)
    {
        return cache.SetStringAsync(
            CacheKey(userId),
            JsonSerializer.Serialize(projects),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });
    }

    public Task InvalidateAsync(int userId) => cache.RemoveAsync(CacheKey(userId));
}
