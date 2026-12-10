using System.Text.Json.Serialization;

namespace TvMaze.Api.Client.Models.User;

public class ShowFollow
{
    [JsonPropertyName("show_id")]
    public int ShowId { get; set; }

    [JsonPropertyName("_embedded")]
    public ShowFollowEmbeddings? Embedded { get; set; }
}

public class ShowFollowEmbeddings
{
    public Show? Show { get; set; }
}

public class PersonFollow
{
    [JsonPropertyName("person_id")]
    public int PersonId { get; set; }

    [JsonPropertyName("_embedded")]
    public PersonFollowEmbeddings? Embedded { get; set; }
}

public class PersonFollowEmbeddings
{
    public Person? Person { get; set; }
}

public class NetworkFollow
{
    [JsonPropertyName("network_id")]
    public int NetworkId { get; set; }

    [JsonPropertyName("_embedded")]
    public NetworkFollowEmbeddings? Embedded { get; set; }
}

public class NetworkFollowEmbeddings
{
    public Network? Network { get; set; }
}

public class WebChannelFollow
{
    [JsonPropertyName("webchannel_id")]
    public int WebChannelId { get; set; }

    [JsonPropertyName("_embedded")]
    public WebChannelFollowEmbeddings? Embedded { get; set; }
}

public class WebChannelFollowEmbeddings
{
    [JsonPropertyName("webchannel")]
    public WebChannel? WebChannel { get; set; }
}
