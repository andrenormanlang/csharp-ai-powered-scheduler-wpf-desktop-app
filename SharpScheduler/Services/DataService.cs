using System;
using System.IO;
using System.Text.Json;
using System.Text.Json.Serialization;
using System.Threading.Tasks;
using SharpScheduler.Models;
using System.Text.Encodings.Web;

namespace SharpScheduler.Services
{
    public class DataService
    {
        private string _filePath = string.Empty;
        private readonly JsonSerializerOptions _jsonOptions;

        public string FilePath
        {
            get => _filePath;
            private set
            {
                if (string.IsNullOrWhiteSpace(value))
                {
                    throw new ArgumentException("File path cannot be empty.", nameof(value));
                }

                _filePath = Path.IsPathRooted(value) 
                    ? value 
                    : Path.Combine(AppDomain.CurrentDomain.BaseDirectory, value);

                // Ensure the directory exists
                string? directory = Path.GetDirectoryName(_filePath);
                if (!string.IsNullOrEmpty(directory) && !Directory.Exists(directory))
                {
                    Directory.CreateDirectory(directory);
                }
            }
        }

        public DataService(string filePath = "applicationData.json")
        {
            FilePath = filePath;

            _jsonOptions = new JsonSerializerOptions
            {
                WriteIndented = true,
                Encoder = JavaScriptEncoder.UnsafeRelaxedJsonEscaping,
                DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
            };
        }

        public void SetFilePath(string filePath)
        {
            FilePath = filePath;
        }

        public async Task SaveDataAsync(ApplicationData data)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            try
            {
                // Create a temporary file first
                string tempPath = _filePath + ".tmp";
                using (FileStream createStream = File.Create(tempPath))
                {
                    await JsonSerializer.SerializeAsync(createStream, data, _jsonOptions);
                    await createStream.FlushAsync();
                }

                // If the target file exists, create a backup
                if (File.Exists(_filePath))
                {
                    string backupPath = _filePath + ".bak";
                    if (File.Exists(backupPath))
                    {
                        File.Delete(backupPath);
                    }
                    File.Move(_filePath, backupPath);
                }

                // Move the temporary file to the target location
                File.Move(tempPath, _filePath);
            }
            catch (Exception ex)
            {
                throw new DataSaveException($"Error saving data to {_filePath}", ex);
            }
        }

        public async Task<ApplicationData> LoadDataAsync()
        {
            if (!File.Exists(_filePath))
            {
                return new ApplicationData();
            }

            try
            {
                using FileStream openStream = File.OpenRead(_filePath);
                var data = await JsonSerializer.DeserializeAsync<ApplicationData>(openStream, _jsonOptions);
                return data ?? new ApplicationData();
            }
            catch (Exception ex)
            {
                // Try to recover from backup if available
                string backupPath = _filePath + ".bak";
                if (File.Exists(backupPath))
                {
                    try
                    {
                        using FileStream backupStream = File.OpenRead(backupPath);
                        var data = await JsonSerializer.DeserializeAsync<ApplicationData>(backupStream, _jsonOptions);
                        if (data != null)
                        {
                            return data;
                        }
                    }
                    catch
                    {
                        // If backup recovery fails, throw the original exception
                    }
                }
                
                throw new DataLoadException($"Error loading data from {_filePath}", ex);
            }
        }

        public async Task<ApplicationData> LoadSampleDataAsync(string sampleFilePath)
        {
            if (!File.Exists(sampleFilePath))
            {
                throw new FileNotFoundException($"Sample data file not found: {sampleFilePath}");
            }

            try
            {
                using FileStream openStream = File.OpenRead(sampleFilePath);
                var data = await JsonSerializer.DeserializeAsync<ApplicationData>(openStream, _jsonOptions);
                return data ?? new ApplicationData();
            }
            catch (Exception ex)
            {
                throw new DataLoadException($"Error loading sample data from {sampleFilePath}", ex);
            }
        }

        public bool DataFileExists()
        {
            return File.Exists(_filePath);
        }

        public string GetCurrentFilePath()
        {
            return _filePath;
        }

        public async Task SaveAsSampleDataAsync(ApplicationData data, string sampleFilePath)
        {
            if (data == null)
            {
                throw new ArgumentNullException(nameof(data));
            }

            try
            {
                using FileStream createStream = File.Create(sampleFilePath);
                await JsonSerializer.SerializeAsync(createStream, data, _jsonOptions);
                await createStream.FlushAsync();
            }
            catch (Exception ex)
            {
                throw new DataSaveException($"Error saving sample data to {sampleFilePath}", ex);
            }
        }
    }
}