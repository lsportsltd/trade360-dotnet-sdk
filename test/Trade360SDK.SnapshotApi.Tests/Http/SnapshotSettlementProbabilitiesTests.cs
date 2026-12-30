using System.Net;
using System.Text;
using Microsoft.Extensions.Options;
using Moq;
using Trade360SDK.Common.Configuration;
using Trade360SDK.Common.Entities.Markets;
using Trade360SDK.SnapshotApi.Entities.Requests;

namespace Trade360SDK.SnapshotApi.Tests;

public class SnapshotSettlementProbabilitiesTests
{
    private const string ZeroValuesResponse = """
        {"Header":{"Type":36},"Body":[{"FixtureId":1,"Markets":[{"Id":3,"Bets":[
          {"Id":10,"Probability":0.5,"PushProbability":0.0},
          {"Id":11,"Probability":0.5,"HalfWinProbability":0.0},
          {"Id":12,"Probability":0.5,"HalfLossProbability":0.0}
        ]}]}]}
        """;

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SnapshotMarkets_ResponsePayload_ReadsSettlementProbabilities(bool useGetEvents)
    {
        var raw = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "asian-handicap-get-fixture-markets.json"));

        var bets = await ReadBetsAsync(raw, useGetEvents);

        Assert.Equal(4, bets.Count);
        AssertProbabilities(bets[10000000112345678], 0.41234, push: 0.25678);
        AssertProbabilities(bets[10000000212345678], 0.52345, halfLoss: 0.26789);
        AssertProbabilities(bets[10000000312345678], 0.47655, halfWin: 0.27891);
        AssertProbabilities(bets[10000000412345678], 0.47654);
    }

    [Theory]
    [InlineData(false)]
    [InlineData(true)]
    public async Task SnapshotMarkets_ZeroValues_KeepsZero(bool useGetEvents)
    {
        var bets = await ReadBetsAsync(ZeroValuesResponse, useGetEvents);

        AssertProbabilities(bets[10], 0.5, push: 0.0);
        AssertProbabilities(bets[11], 0.5, halfWin: 0.0);
        AssertProbabilities(bets[12], 0.5, halfLoss: 0.0);
    }

    private static async Task<Dictionary<long, Bet>> ReadBetsAsync(string response, bool useGetEvents)
    {
        var settings = new Trade360Settings
        {
            SnapshotApiBaseUrl = "https://snapshot.example.com/",
            PrematchPackageCredentials = new PackageCredentials { PackageId = 123 }
        };
        var factory = new Mock<IHttpClientFactory>();
        factory.Setup(f => f.CreateClient(It.IsAny<string>()))
            .Returns(() => new HttpClient(new FixedResponseHandler(response)));

        using var client = new SnapshotPrematchApiClient(factory.Object, Options.Create(settings));
        var request = new GetMarketRequestDto();

        var markets = useGetEvents
            ? Assert.Single(await client.GetEvents(request, CancellationToken.None)).Markets
            : Assert.Single(await client.GetFixtureMarkets(request, CancellationToken.None)).Markets;

        return markets!.SelectMany(m => m.Bets!).ToDictionary(b => b.Id);
    }

    private static void AssertProbabilities(
        Bet bet, double probability, double? push = null, double? halfWin = null, double? halfLoss = null)
    {
        Assert.Equal(probability, bet.Probability);
        Assert.Equal(push, bet.PushProbability);
        Assert.Equal(halfWin, bet.HalfWinProbability);
        Assert.Equal(halfLoss, bet.HalfLossProbability);
    }

    private sealed class FixedResponseHandler(string response) : HttpMessageHandler
    {
        protected override Task<HttpResponseMessage> SendAsync(
            HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent(response, Encoding.UTF8, "application/json")
            });
    }
}
