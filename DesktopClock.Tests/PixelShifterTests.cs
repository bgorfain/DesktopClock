using System;
using DesktopClock.Utilities;

namespace DesktopClock.Tests;

public class PixelShifterTests
{
    [Theory]
    [InlineData(0, 0, true, true)]
    [InlineData(5, 0, true, true)]
    [InlineData(55, 0, true, true)]
    [InlineData(6, 0, true, false)]
    [InlineData(5, 1, true, false)]
    [InlineData(6, 0, false, true)]
    [InlineData(6, 1, false, false)]
    public void IsShiftDue_UsesMinuteBoundaries(int minute, int second, bool enhanced, bool expected)
    {
        var time = new DateTimeOffset(2026, 1, 1, 12, minute, second, TimeSpan.Zero);

        Assert.Equal(expected, PixelShifter.IsShiftDue(time, enhanced));
    }

    [Theory]
    [InlineData(100, 100, -30, 30)]
    [InlineData(0, 100, 0, 30)]
    [InlineData(100, 0, -30, 0)]
    [InlineData(4.75, 8.25, -4, 8)]
    [InlineData(-10, -5, 0, 0)]
    public void EnhancedOffset_UsesAvailableWholePixels(double before, double after, int min, int max)
    {
        var random = new Random(42);
        var seen = new System.Collections.Generic.HashSet<int>();
        for (var i = 0; i < 1000; i++)
        {
            var offset = PixelShifter.EnhancedOffset(random, before, after);
            Assert.InRange(offset, min, max);
            seen.Add(offset);
        }

        Assert.Equal(max - min + 1, seen.Count);
    }

    [Theory]
    [InlineData(50, 0.1, 100, 5)]
    [InlineData(20, 0.5, 4, 4)]
    public void GetEffectiveMaxOffset_ShouldUseWindowSizeRatio(double windowSize, double ratio, int maxOffset, double expected)
    {
        var shifter = new PixelShifter
        {
            MaxPixelOffsetRatio = ratio,
            MaxPixelOffset = maxOffset,
        };

        var effective = shifter.GetEffectiveMaxOffset(windowSize);

        Assert.Equal(expected, effective);
    }

    [Fact]
    public void ShiftX_ShouldBounceDeterministicallyWithinBounds()
    {
        var shifter = new PixelShifter
        {
            PixelsPerShift = 2,
            MaxPixelOffset = 100,
            MaxPixelOffsetRatio = 0.1,
        };

        const double windowSize = 50;
        Assert.Equal(5d, shifter.GetEffectiveMaxOffset(windowSize));

        var expectedShifts = new double[] { 2, 2, 1, -2, -2, -2, -2, -2, 2, 2 };
        foreach (var expected in expectedShifts)
        {
            var shift = shifter.ShiftX(windowSize);
            Assert.Equal(expected, shift);
            Assert.InRange(Math.Abs(shifter.TotalShiftX), 0, 5);
        }
    }

    [Fact]
    public void ShiftY_ShouldBounceDeterministicallyWithinBounds()
    {
        var shifter = new PixelShifter
        {
            PixelsPerShift = 2,
            MaxPixelOffset = 100,
            MaxPixelOffsetRatio = 0.1,
        };

        const double windowSize = 50;
        Assert.Equal(5d, shifter.GetEffectiveMaxOffset(windowSize));

        var expectedShifts = new double[] { 2, 2, 1, -2, -2, -2, -2, -2, 2, 2 };
        foreach (var expected in expectedShifts)
        {
            var shift = shifter.ShiftY(windowSize);
            Assert.Equal(expected, shift);
            Assert.InRange(Math.Abs(shifter.TotalShiftY), 0, 5);
        }
    }

    [Theory]
    [InlineData(0, 50)]
    [InlineData(2, 0)]
    public void ShiftX_WhenDisabled_ReturnsZero(int pixelsPerShift, double windowSize)
    {
        var shifter = new PixelShifter
        {
            PixelsPerShift = pixelsPerShift,
            MaxPixelOffset = 10,
            MaxPixelOffsetRatio = 0.1,
        };

        var shift = shifter.ShiftX(windowSize);

        Assert.Equal(0, shift);
        Assert.Equal(0, shifter.TotalShiftX);
    }

    [Fact]
    public void DefaultValues_ShouldBeExpected()
    {
        var shifter = new PixelShifter();

        Assert.Equal(1, shifter.PixelsPerShift);
        Assert.Equal(4, shifter.MaxPixelOffset);
        Assert.Equal(0.1, shifter.MaxPixelOffsetRatio, 5);
    }
}
