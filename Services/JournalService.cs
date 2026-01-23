using SQLite;
using MyJournal.Models;
using Microsoft.Maui.Storage;

namespace MyJournal.Services
{
    public class JournalService
    {
        private SQLiteAsyncConnection? _database;

        private async Task Init()
        {
            if (_database is not null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "MyJournal.db3");
            _database = new SQLiteAsyncConnection(dbPath);
            await _database.CreateTableAsync<JournalEntry>();
        }

        public async Task<List<JournalEntry>> GetEntriesAsync(string searchTerm = "")
        {
            await Init();
            if (_database == null) return new List<JournalEntry>();

            var query = _database.Table<JournalEntry>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(i => i.Title.Contains(searchTerm) || i.Content.Contains(searchTerm));
            }

            return await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }

        public async Task<bool> SaveEntryAsync(JournalEntry entry)
        {
            await Init();
            if (_database == null) return false;

            var today = DateTime.Today;
            var entryExists = await _database.Table<JournalEntry>()
                .Where(x => x.CreatedAt >= today)
                .FirstOrDefaultAsync();

            if (entry.Id == 0 && entryExists != null) return false;

            if (entry.Id != 0)
            {
                entry.UpdatedAt = DateTime.Now;
                return await _database.UpdateAsync(entry) > 0;
            }

            entry.CreatedAt = DateTime.Now;
            return await _database.InsertAsync(entry) > 0;
        }

        public async Task<int> GetCurrentStreakAsync()
        {
            await Init();
            if (_database == null) return 0;

            var entries = await _database.Table<JournalEntry>()
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();

            if (!entries.Any()) return 0;

            int streak = 0;
            DateTime checkDate = DateTime.Today;

            foreach (var entry in entries)
            {
                if (entry.CreatedAt.Date == checkDate.Date)
                {
                    streak++;
                    checkDate = checkDate.AddDays(-1);
                }
                else if (entry.CreatedAt.Date < checkDate.Date) break;
            }
            return streak;
        }

        public async Task<int> DeleteEntryAsync(JournalEntry entry)
        {
            await Init();
            return await (_database?.DeleteAsync(entry) ?? Task.FromResult(0));
        }
    }
}