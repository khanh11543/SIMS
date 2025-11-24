namespace SIMS.Interfaces
{
    public interface ICsvDataAccess<T> where T : class
    {
        Task<List<T>> ReadAsync(string filePath);
        Task WriteAsync(string filePath, List<T> data);
    }
}
