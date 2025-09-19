// See https://aka.ms/new-console-template for more information


/*using System;

class ElectricBill
{
    static void Main()
    {
        // Input
        Console.Write("Enter Customer ID: ");
        int customerId = int.Parse(Console.ReadLine());

        Console.Write("Enter Customer Name: ");
        string customerName = Console.ReadLine();

        Console.Write("Enter Units Consumed (KWh): ");
        int units = int.Parse(Console.ReadLine());

        // Calculate charge per unit
        double chargePerUnit;
        if (units < 200)
            chargePerUnit = 1.20;
        else if (units < 400)
            chargePerUnit = 1.50;
        else if (units < 600)
            chargePerUnit = 1.80;
        else
            chargePerUnit = 2.00;

        // Calculate total bill
        double billAmount = units * chargePerUnit;

        // Apply surcharge if needed
        double surcharge = 0;
        if (billAmount > 400)
            surcharge = billAmount * 0.15;

        double totalAmount = billAmount + surcharge;

        // Output
        Console.WriteLine("\n--- Electricity Bill ---");
        Console.WriteLine($"Customer IDNO: {customerId}");
        Console.WriteLine($"Customer Name: {customerName}");
        Console.WriteLine($"Units Consumed: {units}");
        Console.WriteLine($"Charge per Unit: ${chargePerUnit:F2}");
        Console.WriteLine($"Base Amount: ${billAmount:F2}");

        if (surcharge > 0)
            Console.WriteLine($"Surcharge (15%): ${surcharge:F2}");

        Console.WriteLine($"Total Amount to Pay: ${totalAmount:F2}");
    }
}*/

using System;
using System.Collections.Generic;

namespace ElectricityBillingApp
{
    public class Customer
    {
        public int ID { get; set; }
        public string Name { get; set; }
        public int Units { get; set; }
        public double TotalBill { get; set; }

        public void CalculateBill()
        {
            double rate = Units switch
            {
                < 200 => 1.20,
                < 400 => 1.50,
                < 600 => 1.80,
                _ => 2.00
            };

            double baseAmount = Units * rate;
            double surcharge = baseAmount > 400 ? baseAmount * 0.15 : 0;
            TotalBill = baseAmount + surcharge;
        }

        public void Display()
        {
            Console.WriteLine("\n--- Electricity Bill ---");
            Console.WriteLine($"Customer IDNO: {ID}");
            Console.WriteLine($"Customer Name: {Name}");
            Console.WriteLine($"Units Consumed: {Units}");
            Console.WriteLine($"Total Amount to Pay: ${TotalBill:F2}");
        }
    }

    class Program
    {
        static Dictionary<int, Customer> customers = new Dictionary<int, Customer>();

        static void Main()
        {
            while (true)
            {
                Console.WriteLine("\n--- Electricity Billing Menu ---\n");
                Console.WriteLine("1. Add Customer");
                Console.WriteLine("2. Search by Customer ID");
                Console.WriteLine("3. Display All Bills");
                Console.WriteLine("4. Exit\n");
                Console.Write("Choose an option: ");
                string choice = Console.ReadLine();

                switch (choice)
                {
                    case "1":
                        AddCustomer();
                        break;
                    case "2":
                        SearchCustomer();
                        break;
                    case "3":
                        DisplayAll();
                        break;
                    case "4":
                        Console.WriteLine("Exiting...");
                        return;
                    default:
                        Console.WriteLine("Invalid choice. Try again.");
                        break;
                }
            }
        }

        static void AddCustomer()
        {
            Console.Write("Enter Customer ID: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            if (customers.ContainsKey(id))
            {
                Console.WriteLine("Customer ID already exists.");
                return;
            }

            Console.Write("Enter Customer Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Units Consumed: ");
            if (!int.TryParse(Console.ReadLine(), out int units) || units < 0)
            {
                Console.WriteLine("Invalid units.");
                return;
            }

            Customer c = new Customer { ID = id, Name = name, Units = units };
            c.CalculateBill();
            customers[id] = c;

            Console.WriteLine("Customer added successfully.");
            c.Display();
        }

        static void SearchCustomer()
        {
            Console.Write("Enter Customer ID to search: ");
            if (!int.TryParse(Console.ReadLine(), out int id))
            {
                Console.WriteLine("Invalid ID.");
                return;
            }

            if (customers.TryGetValue(id, out Customer c))
            {
                c.Display();
            }
            else
            {
                Console.WriteLine("Customer not found.");
            }
        }

        static void DisplayAll()
        {
            if (customers.Count == 0)
            {
                Console.WriteLine("No customers to display.");
                return;
            }

            foreach (var c in customers.Values)
            {
                c.Display();
            }
        }
    }
}
