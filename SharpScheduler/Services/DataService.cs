using System;
using System.IO;
using System.Text.Json;
using System.Threading.Tasks;
using SharpScheduler.Models;

namespace SharpScheduler.Services
{    /// <summary>
     /// Provides data persistence services for the SharpScheduler application.
     /// Handles loading and saving application data to JSON files with async operations.
     /// </summary>
    public class DataService
    {
        private string _dataFilePath;        
        
        /// <summary>                               
        /// Initializes a new instance of the DataService.                              
        /// Sets up the application data directory and file path using platform-specific locations.
        /// </summary>
        public DataService()
        {
            string appDataPath = Path.Combine(
                Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData),
                "SharpScheduler");

            if (!Directory.Exists(appDataPath))
                Directory.CreateDirectory(appDataPath);

            _dataFilePath = Path.Combine(appDataPath, "data.json");
        }        
        
        /// <summary>      
        /// Asynchronously loads application data from a JSON file.         
        /// Returns default data if file doesn't exist or is invalid.       
        /// </summary>     
        /// <param name="customPath">Optional custom file path, uses default if null</param>     
        /// <returns>Loaded application data or new instance if file not found</returns>      
        /// <exception cref="DataServiceException">Thrown when data loading fails</exception>
        public async Task<ApplicationData> LoadDataAsync(string? customPath = null)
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
        }        
        
        /// <summary>        
        /// Asynchronously saves application data to a JSON file.    
        /// Creates formatted JSON with proper indentation for readability.
        /// </summary>  
        /// <param name="data">The application data to save</param>       
        /// <param name="customPath">Optional custom file path, uses default if null</param>    
        /// <exception cref="DataServiceException">Thrown when data saving fails</exception>
        public async Task SaveDataAsync(ApplicationData data, string? customPath = null)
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