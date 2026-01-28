using SQLite;
using MyJournal.Models;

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
            var query = _database!.Table<JournalEntry>();

            if (!string.IsNullOrWhiteSpace(searchTerm))
            {
                query = query.Where(i => i.Title.Contains(searchTerm) || i.Content.Contains(searchTerm));
            }

            return await query.OrderByDescending(x => x.CreatedAt).ToListAsync();
        }

        public async Task<bool> SaveEntryAsync(JournalEntry entry)
        {
            await Init();
            var today = DateTime.Today;

            //  One entry per day check
            var exists = await _database!.Table<JournalEntry>()
                .Where(x => x.CreatedAt >= today).FirstOrDefaultAsync();

            if (entry.Id == 0 && exists != null) return false;

            if (entry.Id != 0) return await _database.UpdateAsync(entry) > 0;
            return await _database.InsertAsync(entry) > 0;
        }

        // Streak Stats Method
        public async Task<(int Current, int Longest)> GetStreakStatsAsync()
        {
            await Init();
            var entries = await _database!.Table<JournalEntry>().ToListAsync();
            if (!entries.Any()) return (0, 0);

            var dates = entries.Select(x => x.CreatedAt.Date).Distinct().OrderByDescending(d => d).ToList();

            int current = 0;
            DateTime checkDate = DateTime.Today;

            if (dates.FirstOrDefault() < checkDate.AddDays(-1)) return (0, 0);

            foreach (var date in dates)
            {
                if (date == checkDate || date == checkDate.AddDays(-1))
                {
                    current++;
                    checkDate = date.AddDays(-1);
                }
                else break;
            }
            return (current, current); 
        }

        public async Task<int> DeleteEntryAsync(JournalEntry entry)
        {
            await Init();
            return await _database!.DeleteAsync(entry);
        }
    }
}