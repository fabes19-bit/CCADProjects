namespace Assignment3_4;

/// <summary>
/// Standard cup sizes available for beverages.
/// </summary>
public enum BeverageSize
{
    Small,
    Medium,
    Large
}

/// <summary>
/// Abstract base class representing a generic beverage.
/// Provides common properties and enforces an abstract contract for derived classes.
/// </summary>
public abstract class Beverage
{
    /// <summary>
    /// Unique identifier for the beverage.
    /// </summary>
    public int BeverageId { get; set; }

    /// <summary>
    /// Display name of the beverage.
    /// </summary>
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// Serving size of the beverage.
    /// </summary>
    public BeverageSize Size { get; set; } = BeverageSize.Medium;

    /// <summary>
    /// Unit price of the beverage.
    /// </summary>
    public decimal Price { get; set; }

    /// <summary>
    /// Indicates whether the beverage is served hot (true) or iced (false).
    /// </summary>
    public bool IsHot { get; set; } = true;

    /// <summary>
    /// Computed display label for serving temperature.
    /// </summary>
    public string ServingStyle => IsHot ? "Hot" : "Iced";

    /// <summary>
    /// Abstract category name that derived classes must specify.
    /// </summary>
    public abstract string Category { get; }

    protected Beverage() { }

    protected Beverage(int beverageId, string name, BeverageSize size, decimal price, bool isHot)
    {
        BeverageId = beverageId;
        Name = name;
        Size = size;
        Price = price;
        IsHot = isHot;
    }

    /// <summary>
    /// Returns a formatted summary of the beverage. Must be implemented by derived classes.
    /// </summary>
    public abstract string GetDescription();
}
