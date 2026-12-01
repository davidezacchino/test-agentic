using System;
using System.Globalization;

namespace LegacyPoc
{
    public static class Program
    {
        public static int Main(string[] args)
        {
            if (args.Length != 2) return 2;
            decimal amount, percent;
            if (!decimal.TryParse(args[0], NumberStyles.Number,
                CultureInfo.InvariantCulture, out amount)) return 2;
            if (!decimal.TryParse(args[1], NumberStyles.Number,
                CultureInfo.InvariantCulture, out percent)) return 2;
            try
            {
                Console.WriteLine(DiscountCalculator.Apply(amount, percent)
                    .ToString("0.00", CultureInfo.InvariantCulture));
                return 0;
            }
            catch (ArgumentOutOfRangeException)
            {
                Console.WriteLine("INVALID_INPUT");
                return 3;
            }
        }
    }
}
