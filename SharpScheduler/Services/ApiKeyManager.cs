using System;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Text.RegularExpressions;
using Microsoft.Win32;
using System.Security;

namespace SharpScheduler.Services
{
    /// <summary>
    /// Manages secure storage and retrieval of API keys for external services.
    /// Demonstrates secure credential management with encryption and Windows-integrated security.
    /// Educational focus: Security best practices, encryption, and secure storage patterns.
    /// </summary>
    public static class ApiKeyManager
    {
        // Registry keys for storing the encrypted API key
        private const string RegistryKey = @"SOFTWARE\SharpScheduler";
        private const string ApiKeyName = "GeminiApiKey";
        
        // Entropy for additional security in the protected data
        private static readonly byte[] _entropy = Encoding.Unicode.GetBytes("SharpScheduler_ApiKey_Entropy");

        /// <summary>
        /// Checks if an API key has been saved.
        /// </summary>
        /// <returns>True if an API key exists, otherwise false.</returns>
        public static bool HasApiKey()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey);
                return key?.GetValue(ApiKeyName) != null;
            }
            catch (Exception)
            {
                // If there's any error reading the registry, assume no key is available
                return false;
            }
        }

        /// <summary>
        /// Gets the saved API key, decrypting it using Windows Data Protection API.
        /// </summary>
        /// <returns>The decrypted API key.</returns>
        /// <exception cref="InvalidOperationException">Thrown if no API key is saved.</exception>
        /// <exception cref="SecurityException">Thrown if decryption fails.</exception>
        public static string GetApiKey()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey);
                if (key == null || key.GetValue(ApiKeyName) is not byte[] encryptedData || encryptedData.Length == 0)
                {
                    throw new InvalidOperationException("No API key has been saved.");
                }
                
                // Decrypt the data using Windows Data Protection
                byte[] decryptedData = ProtectedData.Unprotect(encryptedData, _entropy, DataProtectionScope.CurrentUser);
                return Encoding.Unicode.GetString(decryptedData);
            }
            catch (CryptographicException ex)
            {
                throw new SecurityException("Failed to decrypt API key.", ex);
            }
        }

        /// <summary>
        /// Sets and securely saves an API key using Windows Data Protection API.
        /// </summary>
        /// <param name="apiKey">The API key to save.</param>
        /// <exception cref="ArgumentException">Thrown if the API key is invalid.</exception>
        /// <exception cref="SecurityException">Thrown if encryption fails.</exception>
        public static void SetApiKey(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                throw new ArgumentException("API key cannot be empty.", nameof(apiKey));

            if (!IsValidApiKeyFormat(apiKey))
                throw new ArgumentException("Invalid API key format.", nameof(apiKey));

            try
            {
                // Convert the API key to bytes
                byte[] apiKeyBytes = Encoding.Unicode.GetBytes(apiKey);
                
                // Encrypt the data using Windows Data Protection
                byte[] encryptedData = ProtectedData.Protect(apiKeyBytes, _entropy, DataProtectionScope.CurrentUser);
                
                // Save to registry
                using var key = Registry.CurrentUser.CreateSubKey(RegistryKey);
                key.SetValue(ApiKeyName, encryptedData, RegistryValueKind.Binary);
            }
            catch (CryptographicException ex)
            {
                throw new SecurityException("Failed to encrypt and save API key.", ex);
            }
        }

        /// <summary>
        /// Removes the saved API key from storage.
        /// </summary>
        /// <returns>True if the key was successfully removed, otherwise false.</returns>
        public static bool RemoveApiKey()
        {
            try
            {
                using var key = Registry.CurrentUser.OpenSubKey(RegistryKey, true);
                if (key != null)
                {
                    key.DeleteValue(ApiKeyName, false);
                    return true;
                }
                return false;
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Validates the format of the Google Gemini API key.
        /// </summary>
        /// <param name="apiKey">The API key to validate.</param>
        /// <returns>True if the API key format is valid, otherwise false.</returns>
        public static bool IsValidApiKeyFormat(string apiKey)
        {
            if (string.IsNullOrWhiteSpace(apiKey))
                return false;
                
            // Google has more than one kind of key, so only catch obvious mistakes such as pasted text
            return apiKey.Length >= 30 && apiKey.All(c => char.IsAsciiLetterOrDigit(c) || c is '-' or '_' or '.');
        }
    }
}