using InterestMatch.Api.Data;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Services;

public static class InterestSelectionHelper
{
    public static async Task<List<int>> ResolveInterestIdsAsync(
        AppDbContext dbContext,
        IEnumerable<string>? primarySlugs,
        IEnumerable<string>? fallbackSlugs,
        IReadOnlyCollection<int> ids,
        CancellationToken cancellationToken)
    {
        var normalizedSlugs = primarySlugs
            .Concat(fallbackSlugs ?? [])
            .Where(x => !string.IsNullOrWhiteSpace(x))
            .Select(x => x.Trim())
            .Distinct(StringComparer.OrdinalIgnoreCase)
            .ToList();

        if (normalizedSlugs.Count > 0)
        {
            return await dbContext.Interests
                .Where(x => normalizedSlugs.Contains(x.Slug))
                .Select(x => x.Id)
                .ToListAsync(cancellationToken);
        }

        return await dbContext.Interests
            .Where(x => ids.Contains(x.Id))
            .Select(x => x.Id)
            .ToListAsync(cancellationToken);
    }
}
