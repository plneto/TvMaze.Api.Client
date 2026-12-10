using System;
using System.Net;
using System.Net.Http;

namespace TvMaze.Api.Client.Exceptions;

public class UnexpectedResponseStatusException : HttpRequestException
{
    public HttpStatusCode HttpResponseStatusCode { get; }

    /// <summary>
    /// The body of the response, if it could be read; for TVmaze errors usually a JSON object with a "message",
    /// or the validation errors of a 422 response.
    /// </summary>
    public string? ResponseBody { get; }

    public UnexpectedResponseStatusException(HttpStatusCode statusCode)
        : this($"Received unexpected response status \"{statusCode}\".", statusCode)
    {
    }

    public UnexpectedResponseStatusException(string message, HttpStatusCode statusCode, Exception? innerException = null)
        : this(message, statusCode, innerException, null)
    {
    }

    public UnexpectedResponseStatusException(string message, HttpStatusCode statusCode, Exception? innerException, string? responseBody)
        : base(message, innerException)
    {
        HttpResponseStatusCode = statusCode;
        ResponseBody = responseBody;
    }
}
