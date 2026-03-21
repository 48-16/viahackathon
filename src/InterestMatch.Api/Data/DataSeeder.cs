
using System.Text.Json;
using InterestMatch.Api.Models.Sql;
using Microsoft.EntityFrameworkCore;

namespace InterestMatch.Api.Data;

public static class DataSeeder
{
    public static async Task SeedAsync(AppDbContext dbContext)
    {
        if (await dbContext.Interests.AnyAsync())
        {
            return;
        }

        var dictionaryPath = Path.Combine(AppContext.BaseDirectory, "SeedData", "interest_dictionary_v1_848_nodes.json");
        if (!File.Exists(dictionaryPath))
        {
            dictionaryPath = Path.Combine(Directory.GetCurrentDirectory(), "SeedData", "interest_dictionary_v1_848_nodes.json");
        }

        if (!File.Exists(dictionaryPath))
        {
            throw new FileNotFoundException("Interest dictionary file was not found.", dictionaryPath);
        }

        await using var stream = File.OpenRead(dictionaryPath);
        var items = await JsonSerializer.DeserializeAsync<List<InterestSeedItem>>(stream, new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true
        }) ?? [];

        var slugToInterest = new Dictionary<string, Interest>(StringComparer.OrdinalIgnoreCase);

        foreach (var item in items.OrderBy(x => x.Level).ThenBy(x => x.Slug, StringComparer.OrdinalIgnoreCase))
        {
            var entity = new Interest
            {
                Slug = item.Slug,
                Label = item.Label,
                ParentSlug = item.ParentSlug,
                Level = item.Level,
                ManualSelectable = item.ManualSelectable,
                Inferable = item.Inferable,
                ParentId = item.ParentSlug is not null && slugToInterest.TryGetValue(item.ParentSlug, out var parent)
                    ? parent.Id
                    : null
            };

            dbContext.Interests.Add(entity);
            await dbContext.SaveChangesAsync();
            slugToInterest[entity.Slug] = entity;
        }
    }

    private sealed class InterestSeedItem
    {
        public string Slug { get; set; } = string.Empty;
        public string Label { get; set; } = string.Empty;
        public string? ParentSlug { get; set; }
        public int Level { get; set; }
        public bool ManualSelectable { get; set; }
        public bool Inferable { get; set; }
    }
}
