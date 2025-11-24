using SIMS.Interfaces;
using SIMS.Models;

namespace SIMS.Repositories
{
    public class GradeRepository : CsvRepository<Grade>
    {
        public GradeRepository(ICsvDataAccess<Grade> csvDataAccess) : base(csvDataAccess, "Data/grades.csv")
        {
        }

        public override async Task<Grade?> GetByIdAsync(int id)
        {
            return await Task.FromResult(_data.FirstOrDefault(g => g.Id == id));
        }

        public override async Task<bool> DeleteAsync(int id)
        {
            var entity = _data.FirstOrDefault(g => g.Id == id);
            if (entity != null)
            {
                _data.Remove(entity);
                await SaveAsync();
                return true;
            }
            return false;
        }

        public override async Task<Grade> UpdateAsync(Grade entity)
        {
            var existing = _data.FirstOrDefault(g => g.Id == entity.Id);
            if (existing != null)
            {
                var index = _data.IndexOf(existing);
                _data[index] = entity;
                await SaveAsync();
            }
            return entity;
        }
    }
}
