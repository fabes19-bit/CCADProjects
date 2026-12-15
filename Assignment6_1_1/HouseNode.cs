namespace Assignment6_1_1
{
    /// <summary>
    /// Represents a single node in a singly linked list of houses.
    /// Holds house data and a reference pointer to the Next node.
    /// </summary>
    public class HouseNode
    {
        public int HouseNumber { get; set; }
        public string BriefAddress { get; set; }
        public string HouseType { get; set; }

        // Pointer to the next node in the singly linked list (null at the tail)
        public HouseNode? Next { get; set; }

        public HouseNode(int houseNumber, string briefAddress, string houseType)
        {
            HouseNumber = houseNumber;
            BriefAddress = briefAddress;
            HouseType = houseType;
            Next = null;
        }

        public override string ToString()
        {
            return $"House #{HouseNumber} | Address: {BriefAddress} | Type: {HouseType}";
        }
    }
}
