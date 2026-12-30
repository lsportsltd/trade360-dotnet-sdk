using System.Text.Json;
using Trade360SDK.Common.Entities.Markets;
using Xunit;

namespace Trade360SDK.Common.Tests
{
    public class BetTests
    {
        [Fact]
        public void Properties_ShouldGetAndSetValues()
        {
            var bet = new Bet
            {
                Id = 2,
                Name = "Bet2",
                ProviderBetId = "PBID123",
                CalculatedMargin = 1.5f
            };
            Assert.Equal(2, bet.Id);
            Assert.Equal("Bet2", bet.Name);
            Assert.Equal("PBID123", bet.ProviderBetId);
            Assert.Equal(1.5f, bet.CalculatedMargin);
        }

        [Fact]
        public void ProviderBetId_ShouldAllowNull()
        {
            var bet = new Bet();
            Assert.Null(bet.ProviderBetId);
            Assert.Null(bet.CalculatedMargin);
        }

        [Theory]
        [InlineData(nameof(Bet.PushProbability), "0.23456", 0.23456)]
        [InlineData(nameof(Bet.HalfWinProbability), "0.3456", 0.3456)]
        [InlineData(nameof(Bet.HalfLossProbability), "0.00001", 0.00001)]
        [InlineData(nameof(Bet.PushProbability), "0", 0.0)]
        [InlineData(nameof(Bet.HalfWinProbability), "0.0", 0.0)]
        [InlineData(nameof(Bet.HalfLossProbability), "0.0", 0.0)]
        public void Deserialize_SettlementProbability_PopulatesOnlyThatField(string field, string raw, double expected)
        {
            var bet = JsonSerializer.Deserialize<Bet>(
                $$$"""{"Id":1,"Name":"1","Probability":0.42,"{{{field}}}":{{{raw}}}}""")!;

            Assert.Equal(0.42, bet.Probability);
            Assert.Equal(field == nameof(Bet.PushProbability) ? expected : null, bet.PushProbability);
            Assert.Equal(field == nameof(Bet.HalfWinProbability) ? expected : null, bet.HalfWinProbability);
            Assert.Equal(field == nameof(Bet.HalfLossProbability) ? expected : null, bet.HalfLossProbability);
        }

        [Theory]
        [InlineData("""{"Id":1,"Name":"1"}""")]
        [InlineData("""{"Id":1,"PushProbability":null,"HalfWinProbability":null,"HalfLossProbability":null}""")]
        public void Deserialize_AbsentOrNullSettlementProbabilities_LeavesThemNull(string json)
        {
            var bet = JsonSerializer.Deserialize<Bet>(json)!;

            Assert.Null(bet.PushProbability);
            Assert.Null(bet.HalfWinProbability);
            Assert.Null(bet.HalfLossProbability);
        }

        [Fact]
        public void Serialize_SettlementProbabilities_KeepsZeroAndOmitsNull()
        {
            var empty = JsonSerializer.Serialize(new Bet { Id = 1 });
            Assert.DoesNotContain(nameof(Bet.PushProbability), empty);
            Assert.DoesNotContain(nameof(Bet.HalfWinProbability), empty);
            Assert.DoesNotContain(nameof(Bet.HalfLossProbability), empty);

            var json = JsonSerializer.Serialize(new Bet
            {
                Id = 1,
                PushProbability = 0,
                HalfWinProbability = 0,
                HalfLossProbability = 0
            });
            Assert.Contains("\"PushProbability\":0", json);
            Assert.Contains("\"HalfWinProbability\":0", json);
            Assert.Contains("\"HalfLossProbability\":0", json);
        }
    }
} 