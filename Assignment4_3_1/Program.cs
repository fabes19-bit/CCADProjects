using System;

namespace Assignment4_3_1
{
    public class Program
    {
        public static void Main(string[] args)
        {
            Console.WriteLine("==========================================================");
            Console.WriteLine("      Assignment 4.3 - Question 1: Electricity Bill       ");
            Console.WriteLine("==========================================================\n");

            int customerId = ReadPositiveInt("Customer IDNO: ");
            Console.Write("Customer Name: ");
            string customerName = Console.ReadLine()?.Trim() ?? "Customer";
            if (string.IsNullOrWhiteSpace(customerName)) customerName = "Customer";

            int unitsConsumed = ReadNonNegativeInt("Units Consumed: ");

            CalculateAndPrintBill(customerId, customerName, unitsConsumed);
        }

        public static decimal GetRatePerUnit(int units)
        {
            if (units < 200) return 1.20m;
            if (units < 400) return 1.50m;
            if (units < 600) return 1.80m;
            return 2.00m;
        }

        public static void CalculateAndPrintBill(int customerId, string customerName, int unitsConsumed)
        {
            decimal rate = GetRatePerUnit(unitsConsumed);
            decimal amountCharges = unitsConsumed * rate;
            decimal surcharge = amountCharges > 400m ? amountCharges * 0.15m : 0m;
            decimal netAmount = amountCharges + surcharge;

            Console.WriteLine("\n--- Electricity Bill ---");
            Console.WriteLine($"Customer IDNO :{customerId}");
            Console.WriteLine($"Customer Name :{customerName}");
            Console.WriteLine($"unit Consumed :{unitsConsumed}");
            Console.WriteLine($"Amount Charges @$ {rate:F2} per unit : {amountCharges:F2}");
            Console.WriteLine($"Surcharge Amount : {surcharge:F2}");
            Console.WriteLine($"Net Amount Paid By the Customer : {netAmount:F2}");
        }

        private static int ReadPositiveInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null) Environment.Exit(0);
                if (int.TryParse(line.Trim(), out int val) && val > 0) return val;
                Console.WriteLine("Please enter a valid positive integer.");
            }
        }

        private static int ReadNonNegativeInt(string prompt)
        {
            while (true)
            {
                Console.Write(prompt);
                string? line = Console.ReadLine();
                if (line == null) Environment.Exit(0);
                if (int.TryParse(line.Trim(), out int val) && val >= 0) return val;
                Console.WriteLine("Please enter a valid non-negative integer.");
            }
        }
    }
}
