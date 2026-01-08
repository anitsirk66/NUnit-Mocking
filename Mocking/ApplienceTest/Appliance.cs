using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplianceProject
{
    public class Appliance
    {
        public string Code { get; set; }
        public string Manufacturer { get; set; }
        public string Type { get; set; }
        public decimal Price { get; set; }
        public double Consumption { get; set; }
        public string Efficiency { get; set; }
        public int Quantity { get; set; }

        public Appliance(string code, string manufacturer, string type, decimal price, double consumption, string efficiency, int quantity)
        {
            Code = code;
            Manufacturer = manufacturer;
            Type = type;
            Price = price;
            Consumption = consumption;
            Efficiency = efficiency;
            Quantity = quantity;
        }

        public double CalculateEnergyEfficiency()
        {
            double result;
            switch (Efficiency)
            {
                case "A++": result = 1.0; break;
                case "A+": result = 1.2; break;
                case "A": result = 1.2; break;
                case "B": result = 2.0; break;
                case "C": result = 2.5; break;
                default: result = 3.0; break;
            };
            return result;
        }

        public override string ToString()
        {
            return $"{Code}: {Manufacturer} - {Type} - {Price} - {Consumption} - {Efficiency} - {Quantity}";
        }

    }
}
