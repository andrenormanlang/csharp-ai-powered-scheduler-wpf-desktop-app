using System;

namespace SharpScheduler.Services
{
    public class DataServiceException : Exception
    {
        public DataServiceException(string message) : base(message)
        {
        }

        public DataServiceException(string message, Exception innerException) 
            : base(message, innerException)
        {
        }
    }

    public class DataLoadException : DataServiceException
    {
        public DataLoadException(string message) : base(message) { }
        public DataLoadException(string message, Exception innerException) : base(message, innerException) { }
    }

    public class DataSaveException : DataServiceException
    {
        public DataSaveException(string message) : base(message) { }
        public DataSaveException(string message, Exception innerException) : base(message, innerException) { }
    }
}