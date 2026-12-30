using Microsoft.Extensions.Logging.Abstractions;
using Moq;
using Trade360SDK.Common.Entities.Markets;
using Trade360SDK.Common.Entities.MessageTypes;
using Trade360SDK.Common.Models;
using Trade360SDK.Feed.Converters;
using Trade360SDK.Feed.FeedType;
using Trade360SDK.Feed.RabbitMQ.Resolvers;

namespace Trade360SDK.Feed.RabbitMQ.Tests;

public class MessageProcessorSettlementProbabilitiesTests
{
    private readonly MessageProcessor<MarketUpdate, PreMatch> _processor;
    private MarketUpdate? _received;

    public MessageProcessorSettlementProbabilitiesTests()
    {
        var handler = new Mock<IEntityHandler<MarketUpdate, PreMatch>>();
        handler
            .Setup(h => h.ProcessAsync(
                It.IsAny<TransportMessageHeaders?>(), It.IsAny<MessageHeader?>(), It.IsAny<MarketUpdate?>()))
            .Callback<TransportMessageHeaders?, MessageHeader?, MarketUpdate?>((_, _, update) => _received = update)
            .Returns(Task.CompletedTask);

        var services = new Mock<IServiceProvider>();
        services.Setup(s => s.GetService(typeof(IEntityHandler<MarketUpdate, PreMatch>))).Returns(handler.Object);

        _processor = new MessageProcessor<MarketUpdate, PreMatch>(services.Object, NullLoggerFactory.Instance);
    }

    [Fact]
    public async Task ProcessAsync_MarketUpdatePayload_ReadsSettlementProbabilities()
    {
        var raw = await File.ReadAllTextAsync(
            Path.Combine(AppContext.BaseDirectory, "Fixtures", "asian-handicap-market-update-type3.json"));
        var message = JsonWrappedMessageObjectConverter.ConvertJsonToMessage(raw);

        await _processor.ProcessAsync(typeof(MarketUpdate), null, message.Header, message.Body);

        var market = Assert.Single(Assert.Single(_received!.Events!).Markets!);
        var bets = market.Bets!.ToDictionary(b => b.Id);
        Assert.Equal(3, market.Id);
        Assert.Equal(4, bets.Count);

        AssertProbabilities(bets[10000000112345678], 0.41234, push: 0.25678);
        AssertProbabilities(bets[10000000212345678], 0.52345, halfLoss: 0.26789);
        AssertProbabilities(bets[10000000312345678], 0.47655, halfWin: 0.27891);
        AssertProbabilities(bets[10000000412345678], 0.47654);
    }

    [Theory]
    [InlineData(nameof(Bet.PushProbability))]
    [InlineData(nameof(Bet.HalfWinProbability))]
    [InlineData(nameof(Bet.HalfLossProbability))]
    public async Task ProcessAsync_ValueThenZeroThenAbsent_DoesNotKeepEarlierValue(string field)
    {
        var withValue = await ProcessBetAsync($",\"{field}\":0.25");
        var withZero = await ProcessBetAsync($",\"{field}\":0.0");
        var cleared = await ProcessBetAsync(string.Empty);

        AssertOnly(field, 0.25, withValue);
        AssertOnly(field, 0.0, withZero);
        AssertProbabilities(cleared, 0.5);
    }

    private async Task<Bet> ProcessBetAsync(string extraField)
    {
        var body = "{\"Events\":[{\"FixtureId\":1,\"Markets\":[{\"Id\":3,\"Bets\":["
                   + "{\"Id\":10,\"Probability\":0.5" + extraField + "}]}]}]}";

        await _processor.ProcessAsync(typeof(MarketUpdate), null, new MessageHeader { Type = 3 }, body);

        return Assert.Single(Assert.Single(Assert.Single(_received!.Events!).Markets!).Bets!);
    }

    private static void AssertOnly(string field, double value, Bet bet) =>
        AssertProbabilities(
            bet,
            0.5,
            push: field == nameof(Bet.PushProbability) ? value : null,
            halfWin: field == nameof(Bet.HalfWinProbability) ? value : null,
            halfLoss: field == nameof(Bet.HalfLossProbability) ? value : null);

    private static void AssertProbabilities(
        Bet bet, double probability, double? push = null, double? halfWin = null, double? halfLoss = null)
    {
        Assert.Equal(probability, bet.Probability);
        Assert.Equal(push, bet.PushProbability);
        Assert.Equal(halfWin, bet.HalfWinProbability);
        Assert.Equal(halfLoss, bet.HalfLossProbability);
    }
}
