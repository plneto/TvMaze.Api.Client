using System.Net;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Tests.Fakes;

/// <summary>
/// Records requests and answers them with queued responses. Once only one queued response is
/// left it is repeated for every later request; with none queued, requests get an empty 200.
/// </summary>
public sealed class FakeHttpMessageHandler : HttpMessageHandler
{
    private static readonly JsonSerializerOptions JsonOptions = new(JsonSerializerDefaults.Web)
    {
        Converters = { new JsonStringEnumConverter() },
    };

    private readonly Queue<(HttpStatusCode Status, string Body)> _responses = new();

    public List<Uri> Requests { get; } = [];

    /// <summary>
    /// Every request with its method, Authorization header and body (read when the request was sent).
    /// </summary>
    public List<RecordedRequest> RecordedRequests { get; } = [];

    public FakeHttpMessageHandler RespondWith(string body, int status = (int)HttpStatusCode.OK)
    {
        _responses.Enqueue(((HttpStatusCode)status, body));
        return this;
    }

    public FakeHttpMessageHandler RespondWithJson(object body, int status = (int)HttpStatusCode.OK) =>
        RespondWith(JsonSerializer.Serialize(body, JsonOptions), status);

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request.RequestUri!);
        RecordedRequests.Add(new RecordedRequest(
            request.Method.Method,
            request.RequestUri!,
            request.Headers.Authorization?.ToString(),
            request.Content == null ? null : await request.Content.ReadAsStringAsync(cancellationToken),
            request.Content?.Headers.ContentType?.MediaType));

        var (status, body) = _responses.Count switch
        {
            0 => (HttpStatusCode.OK, string.Empty),
            1 => _responses.Peek(),
            _ => _responses.Dequeue(),
        };

        return new HttpResponseMessage(status)
        {
            RequestMessage = request,
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        };
    }
}

public sealed record RecordedRequest(string Method, Uri Uri, string Authorization, string Body, string ContentType);
