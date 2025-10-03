using System;
using System.Runtime.Serialization;

namespace GrammarNazi.Domain.Exceptions;

[Serializable]
public class GeminiApiUnavailableException : Exception
{
    public GeminiApiUnavailableException()
    {
    }

    public GeminiApiUnavailableException(string message) : base(message)
    {
    }

    public GeminiApiUnavailableException(string message, Exception innerException) : base(message, innerException)
    {
    }

    protected GeminiApiUnavailableException(SerializationInfo info, StreamingContext context) : base(info, context)
    {
    }
}