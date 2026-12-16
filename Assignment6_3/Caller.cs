using System;

namespace Assignment6_3
{
    /// <summary>
    /// Represents a customer in the support call queue.
    /// </summary>
    public class Caller
    {
        public int TicketId { get; set; }
        public string CustomerName { get; set; }
        public string PhoneNumber { get; set; }
        public string IssueSummary { get; set; }

        public Caller(int ticketId, string customerName, string phoneNumber, string issueSummary)
        {
            TicketId = ticketId;
            CustomerName = customerName;
            PhoneNumber = phoneNumber;
            IssueSummary = issueSummary;
        }

        public override string ToString()
        {
            return $"Ticket #{TicketId} | {CustomerName} ({PhoneNumber}) - {IssueSummary}";
        }
    }
}
