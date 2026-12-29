using PnL.Domain.Rules;
using Xunit;

namespace PnL.Tests
{
    public class PnLRulesTests
    {
        [Theory]
        [InlineData(0, true)]
        [InlineData(100, false)]
        [InlineData(-100, false)]
        public void IsExcluded_OnlyForZero(int amount, bool expected)
        {
            Assert.Equal(expected, PnLRules.IsExcluded(amount));
        }

    }
}
