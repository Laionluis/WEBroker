namespace OrderAccumulator;

public class ExposureTracker
{
    private const decimal EXPOSURE_LIMIT = 100_000_000m;
    private readonly Dictionary<string, decimal> _exposureBySymbol = new();
    private readonly object _lockObject = new();

    public bool TryAddOrder(string symbol, char side, int quantity, decimal price, out decimal newExposure)
    {
        newExposure = 0;
        decimal orderValue = quantity * price;

        lock (_lockObject)
        {
            if (!_exposureBySymbol.ContainsKey(symbol))
            {
                _exposureBySymbol[symbol] = 0;
            }

            decimal currentExposure = _exposureBySymbol[symbol];
            decimal calculatedExposure = side == '1' 
                ? currentExposure + orderValue 
                : currentExposure - orderValue;

            if (Math.Abs(calculatedExposure) > EXPOSURE_LIMIT)
            {
                return false;
            }

            _exposureBySymbol[symbol] = calculatedExposure;
            newExposure = calculatedExposure;
            return true;
        }
    }

    public decimal GetExposure(string symbol)
    {
        lock (_lockObject)
        {
            return _exposureBySymbol.ContainsKey(symbol) ? _exposureBySymbol[symbol] : 0;
        }
    }
}
