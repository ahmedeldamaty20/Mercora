namespace Mercora.Domain.Common;

internal static class MoneyPrecision
{
    public const int DecimalPlaces = 2;

    public static void Validate(decimal amount, string paramName)
    {
        if (decimal.Round(amount, DecimalPlaces) != amount)
        {
            throw new ArgumentOutOfRangeException(paramName, "Monetary amounts cannot have more than two decimal places.");
        }
    }
}