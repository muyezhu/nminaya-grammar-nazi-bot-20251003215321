using System;
using System.Runtime.Serialization;

namespace GrammarNazi.Domain.Exceptions;

[Serializable]
public class ServiceUnavailableException : Exception
{
    public ServiceUnavailableException()
    {

    }

    public ServiceUnavailableException(string message) : base(message)
    {

    }

    public ServiceUnavailableException(string message, Exception innerException) : base(message, innerException)
    {

    }
}
