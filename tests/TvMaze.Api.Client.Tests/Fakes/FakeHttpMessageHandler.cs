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

    public FakeHttpMessageHandler RespondWith(string body, int status = (int)HttpStatusCode.OK)
    {
        _responses.Enqueue(((HttpStatusCode)status, body));
        return this;
    }

    public FakeHttpMessageHandler RespondWithJson(object body, int status = (int)HttpStatusCode.OK) =>
        RespondWith(JsonSerializer.Serialize(body, JsonOptions), status);

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        Requests.Add(request.RequestUri!);

        var (status, body) = _responses.Count switch
        {
            0 => (HttpStatusCode.OK, string.Empty),
            1 => _responses.Peek(),
            _ => _responses.Dequeue(),
        };

        return Task.FromResult(new HttpResponseMessage(status)
        {
            RequestMessage = request,
            Content = new StringContent(body, Encoding.UTF8, "application/json"),
        });
    }
}
