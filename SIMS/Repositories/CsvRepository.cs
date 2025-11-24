using SIMS.Interfaces;

namespace SIMS.Repositories
{
    public abstract class CsvRepository<T> : IRepository<T> where T : class
    {
        protected readonly ICsvDataAccess<T> _csvDataAccess;
        protected readonly string _filePath;
        protected List<T> _data;

        protected CsvRepository(ICsvDataAccess<T> csvDataAccess, string filePath)
        {
            _csvDataAccess = csvDataAccess;
            _filePath = filePath;
            _data = new List<T>();
            LoadDataAsync().Wait();
        }

        private async Task LoadDataAsync()
        {
            _data = await _csvDataAccess.ReadAsync(_filePath);
        }

        public async Task<IEnumerable<T>> GetAllAsync()
        {
            return await Task.FromResult(_data);
        }

        public abstract Task<T?> GetByIdAsync(int id);

        public async Task<T> AddAsync(T entity)
        {
            _data.Add(entity);
            await SaveAsync();
            return entity;
        }

        public virtual async Task<T> UpdateAsync(T entity)
        {
            await SaveAsync();
            return entity;
        }

        public abstract Task<bool> DeleteAsync(int id);

        public async Task SaveAsync()
        {
            await _csvDataAccess.WriteAsync(_filePath, _data);
        }
    }
}
