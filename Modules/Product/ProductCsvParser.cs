using FarmStore.Modules.Product.Entities;
using FarmStore.Modules.Shared;

namespace FarmStore.Modules.Product;

public class ProductCsvParser
{
    public static ProductEntity ParseFromCsv(string line)
    {
        string[] parts = line.Split(',');

        // Try parsing the ID
        int.TryParse(parts.ElementAtOrDefault(0), out var id);

        return new ProductEntity(
            id,
            parts.ElementAtOrDefault(1) ?? Constants.DefaultValue,
            Convert.ToInt32(parts[2]),
            Convert.ToDecimal(parts[3]),
            parts.ElementAtOrDefault(4) ?? Constants.DefaultValue,
            Convert.ToInt32(parts[5]),
            parts.ElementAtOrDefault(6) ?? Constants.DefaultValue
        );
    }
}