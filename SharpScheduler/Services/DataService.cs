using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using SharpScheduler.Models;

namespace SharpScheduler.Services
{
    public class DataService
    {
        private string _dataFilePath;

        public DataService()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SharpScheduler");
            
            if (!Directory.Exists(appDataPath))
                Directory.CreateDirectory(appDataPath);

            _dataFilePath = Path.Combine(appDataPath, "data.json");
        }        public async Task<ApplicationData> LoadDataAsync(string? customPath = null)
        {
            try
            {
                string filePath = !string.IsNullOrEmpty(customPath) ? customPath : _dataFilePath;
                
                if (!File.Exists(filePath))
                    return new ApplicationData();

                string jsonData = await File.ReadAllTextAsync(filePath);
                var options = new JsonSerializerOptions
                {
                    PropertyNameCaseInsensitive = true
                };
                var data = JsonSerializer.Deserialize<ApplicationData>(jsonData, options);
                return data ?? new ApplicationData();
            }
            catch (Exception ex)
            {
                throw new DataServiceException($"Failed to load application data: {ex.Message}", ex);
            }
        }        public async Task SaveDataAsync(ApplicationData data, string? customPath = null)
        {
            try
            {
                string filePath = !string.IsNullOrEmpty(customPath) ? customPath : _dataFilePath;
                
                var options = new JsonSerializerOptions { WriteIndented = true };
                string jsonData = JsonSerializer.Serialize(data, options);
                await File.WriteAllTextAsync(filePath, jsonData);
            }
            catch (Exception ex)
            {
                throw new DataServiceException($"Failed to save application data: {ex.Message}", ex);
            }
        }
    }
}