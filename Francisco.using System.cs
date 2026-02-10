using System;

/* Author: Shiel Dawn Amon Alojipan
   Position: Cybersecurity Intelligence
   University: Emilio Aguinaldo College
   Project: Codac Logistics Delivery & Fuel Auditor
   Description: This program tracks a driver's weekly fuel expenses and 
   calculates fuel efficiency ratings over a 5-day work week.
*/

namespace CodacLogistics
{
    public class Program
    {
        public static void Main(string[] args)
        {
            // --- Task 1: Driver Profile & Distance Validation ---
            
            Console.Write("Enter Driver's Full Name: ");
            string driverName = Console.ReadLine();

            Console.Write("Enter Weekly Fuel Budget: ");
            decimal fuelBudget = Convert.ToDecimal(Console.ReadLine());

            double totalDistance = 0;
            bool isDistanceInvalid = true;

            // Loop ensures distance is between 1.0 and 5000.0
            while (isDistanceInvalid)
            {
                Console.Write("Enter Total Distance Traveled (1.0 - 5000.0 km): ");
                totalDistance = Convert.ToDouble(Console.ReadLine());

                if (totalDistance >= 1.0 && totalDistance <= 5000.0)
                {
                    isDistanceInvalid = false;
                }
                else
                {
                    Console.WriteLine("Error: Distance must be between 1.0 and 5000.0.");
                }
            }

            // --- Task 2: Fuel Expense Tracking ---

            decimal[] fuelExpenses = new decimal[5];
            decimal totalFuelSpent = 0;

            for (int i = 0; i < fuelExpenses.Length; i++)
            {
                Console.Write($"Enter fuel cost for Day {i + 1}: ");
                fuelExpenses[i] = Convert.ToDecimal(Console.ReadLine());
                totalFuelSpent += fuelExpenses[i]; 
            }

            // --- Task 3: Performance Analysis ---

            decimal averageFuelExpense = totalFuelSpent / 5;
            string efficiencyRating;
            
            // Efficiency Ratio = Distance / Fuel
            double efficiencyRatio = (double)totalFuelSpent > 0 ? totalDistance / (double)totalFuelSpent : 0;

            if (efficiencyRatio > 15)
                efficiencyRating = "High Efficiency";
            else if (efficiencyRatio >= 10)
                efficiencyRating = "Standard Efficiency";
            else
                efficiencyRating = "Low Efficiency / Maintenance Required";

            bool isUnderBudget = totalFuelSpent <= fuelBudget;

            // --- Task 4: The Audit Report ---

            Console.WriteLine("\n--- CODAK LOGISTICS AUDIT REPORT ---");
            Console.WriteLine($"Driver Name: {driverName}");
            Console.WriteLine("5-Day Expense Breakdown:");
            for (int i = 0; i < fuelExpenses.Length; i++)
            {
                // :C formats the number as currency
                Console.WriteLine($"  Day {i + 1}: {fuelExpenses[i]:C}");
            }
            
            Console.WriteLine("------------------------------------");
            Console.WriteLine($"Total Fuel Spent: {totalFuelSpent:C}");
            Console.WriteLine($"Average Daily Expense: {averageFuelExpense:C}");
            Console.WriteLine($"Efficiency Rating: {efficiencyRating}");
            Console.WriteLine($"Stayed Under Budget: {isUnderBudget}");
            Console.WriteLine("------------------------------------\n");
        }
    }
}

0oooooooo