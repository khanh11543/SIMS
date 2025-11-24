using SIMS.Interfaces;
using System.Globalization;
using CsvHelper;
using CsvHelper.Configuration;

namespace SIMS.Helpers
{
    public class CsvDataAccess<T> : ICsvDataAccess<T> where T : class
    {
        public async Task<List<T>> ReadAsync(string filePath)
        {
            try
            {
                if (!File.Exists(filePath))
                {
                    return new List<T>();
                }

                using var reader = new StreamReader(filePath);
                using var csv = new CsvReader(reader, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true,
                    MissingFieldFound = null
                });

                var records = csv.GetRecords<T>().ToList();
                return await Task.FromResult(records);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error reading CSV file: {ex.Message}", ex);
            }
        }

        public async Task WriteAsync(string filePath, List<T> data)
        {
            try
            {
                var directory = Path.GetDirectoryName(filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }

                using var writer = new StreamWriter(filePath);
                using var csv = new CsvWriter(writer, new CsvConfiguration(CultureInfo.InvariantCulture)
                {
                    HasHeaderRecord = true
                });

                await csv.WriteRecordsAsync(data);
            }
            catch (Exception ex)
            {
                throw new Exception($"Error writing CSV file: {ex.Message}", ex);
            }
        }
    }
}
