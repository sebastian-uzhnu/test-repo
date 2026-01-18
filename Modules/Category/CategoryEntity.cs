namespace FarmStore.Modules.Category.Entities;

public struct CategoryEntity
{
    public int Id { get; set; }
    public string Name { get; set; }

    // опис категорії
    public string Description { get; set; }

    // TODO: change to DateTime 
    public string DateCreated { get; set; }

    public string ToCsv()
    {
        return "1,milk,another,2025-01-2";
    }
}