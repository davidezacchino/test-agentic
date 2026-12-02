using System;

namespace LegacyPoc
{
    public static class DiscountCalculator
    {
        public static decimal Apply(decimal amount, decimal percent)
        {
            if (amount < 0m)
            {
                throw new ArgumentOutOfRangeException(nameof(amount));
            }

            if (percent < 0m || percent > 100m)
            {
                throw new ArgumentOutOfRangeException(nameof(percent));
            }

            decimal discountedAmount = amount * ((100m - percent) / 100m);
            return Math.Round(discountedAmount, 2, MidpointRounding.AwayFromZero);
        }
    }
}
