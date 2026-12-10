using System;
using System.Collections.Generic;
using System.Net.Http;
using System.Threading.Tasks;
using TvMaze.Api.Client.Exceptions;
using TvMaze.Api.Client.Extensions;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

public class TagsEndpoint : ITagsEndpoint
{
    // HttpMethod.Patch doesn't exist in netstandard2.0.
    private static readonly HttpMethod Patch = new("PATCH");

    private readonly TvMazeHttpClient _httpClient;

    public TagsEndpoint(TvMazeHttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    /// <inheritdoc />
    public async Task<IEnumerable<Tag>> GetTagsAsync() =>
        await _httpClient.GetAsync<IEnumerable<Tag>>("v1/user/tags") ?? [];

    /// <inheritdoc />
    public async Task<Tag> CreateTagAsync(string name)
    {
        ValidateName(name);

        // POST has no "not found" case, so a 404 is unexpected.
        return await _httpClient.SendForObjectAsync<Tag>(HttpMethod.Post, "v1/user/tags", new TagRequest(name))
               ?? throw new UnexpectedResponseStatusException(System.Net.HttpStatusCode.NotFound);
    }

    /// <inheritdoc />
    public Task<Tag?> UpdateTagAsync(int tagId, string name)
    {
        Guard.Id(tagId, nameof(tagId));
        ValidateName(name);
        return _httpClient.SendForObjectAsync<Tag>(Patch, $"v1/user/tags/{tagId}", new TagRequest(name));
    }

    /// <inheritdoc />
    public Task<bool> DeleteTagAsync(int tagId)
    {
        Guard.Id(tagId, nameof(tagId));
        return _httpClient.SendForSuccessAsync(HttpMethod.Delete, $"v1/user/tags/{tagId}");
    }

    /// <inheritdoc />
    public async Task<IEnumerable<TagInstance>> GetTaggedShowsAsync(int tagId, bool embedShow = false)
    {
        Guard.Id(tagId, nameof(tagId));
        return await _httpClient.GetAsync<IEnumerable<TagInstance>>($"v1/user/tags/{tagId}/shows".AppendEmbed(embedShow, "show")) ?? [];
    }

    /// <inheritdoc />
    public Task<TagInstance?> TagShowAsync(int tagId, int showId)
    {
        Guard.Id(tagId, nameof(tagId));
        Guard.Id(showId, nameof(showId));
        return _httpClient.SendForObjectAsync<TagInstance>(HttpMethod.Put, $"v1/user/tags/{tagId}/shows/{showId}");
    }

    /// <inheritdoc />
    public Task<bool> UntagShowAsync(int tagId, int showId)
    {
        Guard.Id(tagId, nameof(tagId));
        Guard.Id(showId, nameof(showId));
        return _httpClient.SendForSuccessAsync(HttpMethod.Delete, $"v1/user/tags/{tagId}/shows/{showId}");
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new ArgumentNullException(nameof(name));
        }
    }
}
