using System;

namespace SharpScheduler.Services
{
    /// <summary>
    /// Base exception class for data service operations, providing structured error handling.
    /// Demonstrates custom exception design patterns and inheritance hierarchies.
    /// Used for wrapping and categorizing data persistence errors throughout the application.
    /// </summary>
    public class DataServiceException : Exception
    {
        /// <summary>
        /// Initializes a new instance of DataServiceException with a specified error message.
        /// Demonstrates basic exception constructor pattern for user-defined exceptions.
        /// </summary>
        /// <param name="message">The message that describes the error</param>
        public DataServiceException(string message) : base(message)
        {
        }

        /// <summary>
        /// Initializes a new instance of DataServiceException with a message and inner exception.
        /// Demonstrates exception chaining for preserving original error context and stack traces.
        /// </summary>
        /// <param name="message">The error message explaining the reason for the exception</param>
        /// <param name="innerException">The exception that is the cause of the current exception</param>
        public DataServiceException(string message, Exception innerException)
            : base(message, innerException)
        {
        }
    }

    /// <summary>
    /// Specific exception for data loading operations, extending DataServiceException.
    /// Demonstrates exception specialization for categorizing different types of data errors.
    /// Used when file reading, deserialization, or data retrieval operations fail.
    /// </summary>
    public class DataLoadException : DataServiceException
    {
        /// <summary>
        /// Initializes a new instance of DataLoadException with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the load error</param>
        public DataLoadException(string message) : base(message) { }

        /// <summary>
        /// Initializes a new instance of DataLoadException with a message and inner exception.
        /// </summary>
        /// <param name="message">The error message explaining the load failure</param>
        /// <param name="innerException">The exception that caused the load operation to fail</param>
        public DataLoadException(string message, Exception innerException) : base(message, innerException) { }
    }

    /// <summary>
    /// Specific exception for data saving operations, extending DataServiceException.
    /// Used when file writing, serialization, or data persistence operations fail.
    /// Provides clear error categorization for different data operation failures.
    /// </summary>
    public class DataSaveException : DataServiceException
    {
        /// <summary>
        /// Initializes a new instance of DataSaveException with a specified error message.
        /// </summary>
        /// <param name="message">The message that describes the save error</param>
        public DataSaveException(string message) : base(message) { }

        /// <summary>
        /// Initializes a new instance of DataSaveException with a message and inner exception.
        /// </summary>
        /// <param name="message">The error message explaining the save failure</param>
        /// <param name="innerException">The exception that caused the save operation to fail</param>
        public DataSaveException(string message, Exception innerException) : base(message, innerException) { }
    }
}