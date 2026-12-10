using TvMaze.Api.Client.Models;
using Xunit;

namespace TvMaze.Api.Client.Integration.Tests;

public class PeopleEndpointIntegrationTests
{
    private const int MikeVogel = 1;
    private const int BrianKVaughan = 22;
    private const int NotFoundPersonId = int.MaxValue;

    private readonly ITvMazeClient _tvMazeClient = TestClient.Create();

    [Fact]
    public async Task GetPersonMainInformationAsync_WithAllEmbeddings_Success()
    {
        var person = await _tvMazeClient.People.GetPersonMainInformationAsync(
            MikeVogel, PersonEmbeddingFlags.CastCredits | PersonEmbeddingFlags.CrewCredits | PersonEmbeddingFlags.GuestCastCredits);

        Assert.NotNull(person);
        Assert.Equal("Mike Vogel", person.Name);
        Assert.NotEmpty(person.Embedded!.CastCredits);
        Assert.NotEmpty(person.Embedded.GuestCastCredits);
    }

    [Fact]
    public async Task GetPersonMainInformationAsync_NotFound_ReturnsNull()
    {
        Assert.Null(await _tvMazeClient.People.GetPersonMainInformationAsync(NotFoundPersonId));
    }

    [Fact]
    public async Task GetPersonCastCreditsAsync_WithEmbeddings_Success()
    {
        var credits = (await _tvMazeClient.People.GetPersonCastCreditsAsync(
            MikeVogel, CastCreditEmbeddingFlags.Show | CastCreditEmbeddingFlags.Character)).ToList();

        Assert.NotEmpty(credits);
        Assert.All(credits, credit =>
        {
            Assert.NotNull(credit.Embedded?.Show);
            Assert.NotNull(credit.Embedded?.Character);
        });
        Assert.Contains(credits, credit => credit.Embedded!.Show!.Id == 1);
    }

    [Fact]
    public async Task GetPersonCrewCreditsAsync_WithShow_Success()
    {
        var credits = (await _tvMazeClient.People.GetPersonCrewCreditsAsync(BrianKVaughan, embedShow: true)).ToList();

        Assert.NotEmpty(credits);
        Assert.All(credits, credit => Assert.False(string.IsNullOrEmpty(credit.Type)));
        Assert.All(credits, credit => Assert.NotNull(credit.Embedded?.Show));
    }

    [Fact]
    public async Task GetPersonGuestCastCreditsAsync_WithEpisode_Success()
    {
        var credits = (await _tvMazeClient.People.GetPersonGuestCastCreditsAsync(
            MikeVogel, GuestCastCreditEmbeddingFlags.Episode)).ToList();

        Assert.NotEmpty(credits);
        Assert.All(credits, credit => Assert.NotNull(credit.Embedded?.Episode));
    }

    [Fact]
    public async Task GetPersonCreditsAsync_NotFound_ReturnsEmpty()
    {
        Assert.Empty(await _tvMazeClient.People.GetPersonCastCreditsAsync(NotFoundPersonId));
        Assert.Empty(await _tvMazeClient.People.GetPersonCrewCreditsAsync(NotFoundPersonId));
        Assert.Empty(await _tvMazeClient.People.GetPersonGuestCastCreditsAsync(NotFoundPersonId));
    }

    [Fact]
    public async Task GetPeopleAsync_FirstPage_Success()
    {
        var people = (await _tvMazeClient.People.GetPeopleAsync(0)).ToList();

        Assert.NotEmpty(people);
        Assert.True(people.Count <= 1000);
        Assert.All(people, person => Assert.InRange(person.Id, 0, 999));
    }

    [Fact]
    public async Task GetPeopleAsync_PastTheEnd_ReturnsEmpty()
    {
        Assert.Empty(await _tvMazeClient.People.GetPeopleAsync(1_000_000));
    }
}
