using System.Collections.Generic;
using System.Threading.Tasks;
using TvMaze.Api.Client.Models.User;

namespace TvMaze.Api.Client.Endpoints.User;

/// <summary>
/// The user's tags and the shows tagged with them (premium).
/// https://static.tvmaze.com/apidoc/#/tagged_shows
/// </summary>
public interface ITagsEndpoint
{
    Task<IEnumerable<Tag>> GetTagsAsync();

    Task<Tag> CreateTagAsync(string name);

    /// <returns>The updated tag, or null if the tag does not exist.</returns>
    Task<Tag?> UpdateTagAsync(int tagId, string name);

    /// <returns>True if the tag was deleted, false if it does not exist.</returns>
    Task<bool> DeleteTagAsync(int tagId);

    /// <returns>The shows tagged with this tag, or an empty list if the tag does not exist.</returns>
    Task<IEnumerable<TagInstance>> GetTaggedShowsAsync(int tagId, bool embedShow = false);

    /// <returns>The tagged show, or null if the show or tag does not exist.</returns>
    Task<TagInstance?> TagShowAsync(int tagId, int showId);

    /// <returns>True if the show was untagged, false if it was not tagged.</returns>
    Task<bool> UntagShowAsync(int tagId, int showId);
}
