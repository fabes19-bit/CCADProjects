namespace Assignment3_4;

/// <summary>
/// Coffee bean roast profiles.
/// </summary>
public enum RoastLevel
{
    Light,
    Medium,
    Dark,
    Espresso
}

/// <summary>
/// Represents a coffee beverage, inheriting common properties from the abstract Beverage class
/// and adding coffee-specific attributes.
/// </summary>
public class Coffee : Beverage
{
    /// <summary>
    /// Roast profile of the coffee beans.
    /// </summary>
    public RoastLevel Roast { get; set; } = RoastLevel.Medium;

    /// <summary>
    /// Geographic origin or blend source of the beans.
    /// </summary>
    public string Origin { get; set; } = string.Empty;

    /// <summary>
    /// Milk or dairy-alternative option.
    /// </summary>
    public string MilkType { get; set; } = "None";

    /// <summary>
    /// Number of espresso shots included.
    /// </summary>
    public int EspressoShots { get; set; } = 1;

    /// <summary>
    /// Indicates whether the coffee is decaffeinated.
    /// </summary>
    public bool IsDecaf { get; set; }

    /// <summary>
    /// Implements the abstract Category property from Beverage.
    /// </summary>
    public override string Category => "Coffee";

    public Coffee() { }

    public Coffee(
        int beverageId,
        string name,
        BeverageSize size,
        decimal price,
        bool isHot,
        RoastLevel roast,
        string origin,
        string milkType,
        int espressoShots,
        bool isDecaf)
        : base(beverageId, name, size, price, isHot)
    {
        Roast = roast;
        Origin = origin;
        MilkType = milkType;
        EspressoShots = espressoShots;
        IsDecaf = isDecaf;
    }

    /// <summary>
    /// Implements the abstract GetDescription method from Beverage.
    /// </summary>
    public override string GetDescription()
    {
        string decafLabel = IsDecaf ? "Decaf" : "Regular";
        return $"[{BeverageId}] {Size} {ServingStyle} {Name} ({Roast} Roast, {Origin}, {MilkType} milk, {EspressoShots} shot(s), {decafLabel}) - {Price:C}";
    }

    public override string ToString() => GetDescription();
}
