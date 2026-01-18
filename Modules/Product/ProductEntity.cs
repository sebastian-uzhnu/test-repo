namespace FarmStore.Modules.Product.Entities;

public struct ProductEntity
{
    public int Id { get; set; }
    public string Name { get; set; }

    // Reference to Category.Id
    public int CategoryId { get; set; }
    public decimal Price { get; set; }

    // TODO: change to user Enum;
    public string Unit { get; set; }

    // скільки товару в наявності
    public int StockQuantity { get; set; }

    // TODO: change to DateTime
    public string DateCreated { get; set; }

    public ProductEntity(int id, string name, int categoryId, decimal price, string unit, int stockQuantity, string dateCreated)
    {
        Id = id;
        Name = name;
        CategoryId = categoryId;
        Price = price;
        Unit = unit;
        StockQuantity = stockQuantity;
        DateCreated = dateCreated;
    }
}