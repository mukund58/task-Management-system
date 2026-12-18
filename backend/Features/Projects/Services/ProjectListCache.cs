using System.Text.Json;
using Microsoft.Extensions.Caching.Distributed;
using TaskManagement.Features.Projects.DTOs;

namespace TaskManagement.Features.Projects.Services;

public class ProjectListCache(IDistributedCache cache)
{
    private const string CacheKey = "projects:list:v1";

    public async Task<List<ProjectSummaryDto>?> GetAsync()
    {
        var cached = await cache.GetStringAsync(CacheKey);
        return cached is null
            ? null
            : JsonSerializer.Deserialize<List<ProjectSummaryDto>>(cached)
                ?? throw new InvalidDataException("The cached project list is invalid.");
    }

    public Task SetAsync(List<ProjectSummaryDto> projects)
    {
        return cache.SetStringAsync(
            CacheKey,
            JsonSerializer.Serialize(projects),
            new DistributedCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = TimeSpan.FromMinutes(5)
            });
    }

    public Task InvalidateAsync() => cache.RemoveAsync(CacheKey);
}
