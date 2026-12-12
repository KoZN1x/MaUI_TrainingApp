using System;
using MauiTrainApp.Domain.Extensions;
using Xunit;

namespace MauiTrainApp.Tests.Domain;

public class DateOnlyExtensionsTests
{
    [Theory]
    [InlineData(2026, 12, 12, 2026, 12, 7)]
    [InlineData(2026, 12, 7, 2026, 12, 7)]
    [InlineData(2026, 12, 13, 2026, 12, 7)]
    public void StartOfWeek_ReturnsMonday(int y, int m, int d, int ey, int em, int ed)
    {
        Assert.Equal(new DateOnly(ey, em, ed), new DateOnly(y, m, d).StartOfWeek());
    }
}
