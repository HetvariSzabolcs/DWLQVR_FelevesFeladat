using SQLite;

namespace DWLQVR_FelevesFeladat
{
    public class DatabaseService
    {
        private static DatabaseService? _instance;
        public static DatabaseService Instance => _instance ??= new DatabaseService();

        private SQLiteAsyncConnection? _db;

        private async Task InitAsync()
        {
            if (_db != null) return;
            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "photos.db3");
            _db = new SQLiteAsyncConnection(dbPath);
            await _db.CreateTableAsync<PhotoEntry>();
        }

        public async Task<List<PhotoEntry>> GetPhotosAsync()
        {
            await InitAsync();
            return await _db!.Table<PhotoEntry>().OrderByDescending(x => x.CreatedAt).ToListAsync();
        }

        public async Task SavePhotoAsync(PhotoEntry item)
        {
            await InitAsync();
            if (item.Id != 0)
                await _db!.UpdateAsync(item);
            else
                await _db!.InsertAsync(item);
        }

        public async Task DeletePhotoAsync(PhotoEntry item)
        {
            await InitAsync();
            await _db!.DeleteAsync(item);
        }
    }
}