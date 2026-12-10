using Axpo;
using PtWorker.Services;

namespace PtWorker.Tests.Services;

public class PositionAggregatorTests
{
    [Fact]
    public void Aggregate_TwoTrades_ShouldSumVolumesForSamePeriod()
    {
        // Arrange
        var aggregator = new PositionAggregator();

        var tradingDate = new DateTime(2026, 12, 8);

        var trade1 = PowerTrade.Create(tradingDate, 2);
        trade1.Periods[0].SetVolume(100);
        trade1.Periods[1].SetVolume(200);

        var trade2 = PowerTrade.Create(tradingDate, 2);
        trade2.Periods[0].SetVolume(50);
        trade2.Periods[1].SetVolume(75);

        var trades = new[] { trade1, trade2 };

        // Act
        var result = aggregator.Aggregate(trades).ToList();

        // Assert
        Assert.Equal(2, result.Count);
        Assert.Equal(1, result[0].Period);
        Assert.Equal(150, result[0].Volume);
        Assert.Equal(2, result[1].Period);
        Assert.Equal(275, result[1].Volume);
    }

    [Theory]
    [InlineData(100, -20, 80)]
    [InlineData(-100, 50, -50)]
    [InlineData(-100, -50, -150)]
    public void Aggregate_WithNegativeVolumes_ShouldCalculateCorrectTotal(double volume1, double volume2, double expected)
    {
        // Arrange
        var aggregator = new PositionAggregator();

        var tradingDate = new DateTime(2026, 12, 8);

        var trade1 = PowerTrade.Create(tradingDate, 1);
        trade1.Periods[0].SetVolume(volume1);

        var trade2 = PowerTrade.Create(tradingDate, 1);
        trade2.Periods[0].SetVolume(volume2);

        var trades = new[] { trade1, trade2 };

        // Act
        var result = aggregator.Aggregate(trades).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(1, result[0].Period);
        Assert.Equal(expected, result[0].Volume);
    }

    [Fact]
    public void Aggregate_MixedPositiveAndNegativeVolumes_ShouldReturnCorrectTotal()
    {
        // Arrange
        var aggregator = new PositionAggregator();
        var tradingDate = new DateTime(2026, 12, 8);

        var trade1 = PowerTrade.Create(tradingDate, 1);
        trade1.Periods[0].SetVolume(100);

        var trade2 = PowerTrade.Create(tradingDate, 1);
        trade2.Periods[0].SetVolume(-30);

        var trade3 = PowerTrade.Create(tradingDate, 1);
        trade3.Periods[0].SetVolume(50);

        var trades = new[] { trade1, trade2, trade3 };

        // Act
        var result = aggregator.Aggregate(trades).ToList();

        // Assert
        Assert.Single(result);
        Assert.Equal(1, result[0].Period);
        Assert.Equal(120, result[0].Volume);
    }

    [Fact]
    public void Aggregate_NoTrades_ShouldReturnEmptyCollection()
    {
        // Arrange
        var aggregator = new PositionAggregator();

        var trades = Array.Empty<PowerTrade>();

        // Act
        var result = aggregator.Aggregate(trades).ToList();

        // Assert
        Assert.Empty(result);
    }

}