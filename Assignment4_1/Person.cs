namespace Assignment4_1;

/// <summary>
/// Represents a person stored in the personal phone/address book.
/// Required fields per Assignment 4.1: FirstName, LastName, MobilePhone, WorkPhone, Address.
/// </summary>
public class Person
{
    /// <summary>
    /// Person's first name.
    /// </summary>
    public string FirstName { get; set; } = string.Empty;

    /// <summary>
    /// Person's last name.
    /// </summary>
    public string LastName { get; set; } = string.Empty;

    /// <summary>
    /// Full name used as the Dictionary lookup key.
    /// </summary>
    public string FullName => $"{FirstName} {LastName}".Trim();

    /// <summary>
    /// Mobile phone number.
    /// </summary>
    public string MobilePhone { get; set; } = string.Empty;

    /// <summary>
    /// Work phone number.
    /// </summary>
    public string WorkPhone { get; set; } = string.Empty;

    /// <summary>
    /// Residential or mailing address.
    /// </summary>
    public string Address { get; set; } = string.Empty;

    public Person() { }

    public Person(string firstName, string lastName, string mobilePhone, string workPhone, string address)
    {
        FirstName = firstName.Trim();
        LastName = lastName.Trim();
        MobilePhone = mobilePhone.Trim();
        WorkPhone = workPhone.Trim();
        Address = address.Trim();
    }

    public string FormatDetails()
    {
        return $"Name:         {FullName}\r\n" +
               $"Mobile Phone: {(string.IsNullOrWhiteSpace(MobilePhone) ? "N/A" : MobilePhone)}\r\n" +
               $"Work Phone:   {(string.IsNullOrWhiteSpace(WorkPhone) ? "N/A" : WorkPhone)}\r\n" +
               $"Address:      {(string.IsNullOrWhiteSpace(Address) ? "N/A" : Address)}";
    }

    public override string ToString() => $"{FullName} (Mobile: {MobilePhone}, Work: {WorkPhone})";
}
