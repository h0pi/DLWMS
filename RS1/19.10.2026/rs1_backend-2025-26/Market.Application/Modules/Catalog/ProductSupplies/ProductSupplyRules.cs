namespace Market.Application.Modules.Catalog.ProductSupplies;

public static class ProductSupplyRules
{
    public static SupplyStateType GetState(bool isReceived, DateTime expectedAtUtc, DateTime utcToday)
    {
        if (isReceived)
            return SupplyStateType.Primljena;

        return expectedAtUtc.Date < utcToday.Date
            ? SupplyStateType.Kasni
            : SupplyStateType.NaCekanju;
    }

    public static decimal GetSupplyValue(decimal unitCost, int quantity)
        => Math.Round(
            unitCost * quantity,
            2,
            MidpointRounding.AwayFromZero);
}
