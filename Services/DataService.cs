using HS.Models;

namespace HS.Services;

public class DataService : IDataService
{
    public async Task<List<WeightEntry>> GetWeightEntriesAsync(string userId)
    {
        await DatabaseService.EnsureInitializedAsync();
        return await DatabaseService.Connection.Table<WeightEntry>()
            .Where(w => w.UserId == userId)
            .OrderByDescending(w => w.RecordedAt)
            .ToListAsync();
    }

    public async Task<bool> HasWeightEntryOnDateAsync(string userId, DateTime date)
    {
        await DatabaseService.EnsureInitializedAsync();
        var start = date.Date;
        var end = start.AddDays(1);
        var entry = await DatabaseService.Connection.Table<WeightEntry>()
            .Where(w => w.UserId == userId && w.RecordedAt >= start && w.RecordedAt < end)
            .FirstOrDefaultAsync();
        return entry != null;
    }

    public async Task AddWeightEntryAsync(WeightEntry entry)
    {
        await DatabaseService.EnsureInitializedAsync();
        await DatabaseService.Connection.InsertAsync(entry);
    }

    public async Task DeleteWeightEntryAsync(string entryId)
    {
        await DatabaseService.EnsureInitializedAsync();
        await DatabaseService.Connection.DeleteAsync<WeightEntry>(entryId);
    }

    public async Task<UserProfile?> GetProfileAsync(string userId)
    {
        await DatabaseService.EnsureInitializedAsync();
        return await DatabaseService.Connection.Table<UserProfile>()
            .Where(p => p.UserId == userId)
            .FirstOrDefaultAsync();
    }

    public async Task SaveProfileAsync(UserProfile profile)
    {
        await DatabaseService.EnsureInitializedAsync();
        var existing = await DatabaseService.Connection.Table<UserProfile>()
            .Where(p => p.UserId == profile.UserId)
            .FirstOrDefaultAsync();
        if (existing != null)
            await DatabaseService.Connection.UpdateAsync(profile);
        else
            await DatabaseService.Connection.InsertAsync(profile);
    }
}
