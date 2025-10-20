//order processing code for code review:

using System;
using System.Collections.Generic;

namespace orderSystem
{
    public class ordercontroller
    {
        public List<string> orders = new List<string>();
        public Dictionary<string, double> prices = new Dictionary<string, double>();
        public bool log = false;

        public void ADDORDER(string name, double amt)
        {
            if (!prices.ContainsKey(name))
            {
                orders.Add(name);
                prices[name] = amt;
            }
            else
            {
                Console.WriteLine("Duplicate order: " + name);
            }
        }

        public double processOrders(string[] discounts, bool verbose, double tax, string note, bool applyTax)
        {
            double total = 0;
            for (int i = 0; i < orders.Count; i++)
            {
                string o = orders[i];
                double cost = prices[o];
                if (Array.Exists(discounts, d => d == o))
                {
                    cost = cost * 0.9;
                }

                if (applyTax == true)
                    cost = cost + (cost * tax);

                total += cost;

                if (verbose)
                    Console.WriteLine("Processed order: " + o + " $" + cost);
            }

            if (note != null)
                Console.WriteLine("NOTE: " + note);

            if (log)
                System.IO.File.WriteAllText("order_log.txt", "Orders processed: " + orders.Count);

            Console.WriteLine("Total = " + total);
            return total;
        }

        public static void Main(string[] args)
        {
            var oc = new ordercontroller();
            oc.ADDORDER("Laptop", 1000);
            oc.ADDORDER("Mouse", 25);
            oc.ADDORDER("Keyboard", 50);
            oc.log = true;

            string[] discounts = { "Mouse" };
            oc.processOrders(discounts, true, 0.2, "End of day batch", true);
        }
    }
}
