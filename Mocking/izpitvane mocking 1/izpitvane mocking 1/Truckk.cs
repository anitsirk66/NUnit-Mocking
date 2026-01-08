using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace izpitvane_mocking_1
{
    public class Truckk
    {
        private string number;
        private double loadCapacity;
        private IFreight freight;

        public Truckk(string number, double loadCapacity)
        {
            Number = number;
            LoadCapacity = loadCapacity;
            freight = new Freight("aaa", 0, "wood", false);
        }

        public string Number
        {
            get => this.number;
            set
            {
                if (value == string.Empty)
                {
                    throw new ArgumentException("Number cannot be empty");
                }
                number = value;
            }
        }
        public double LoadCapacity
        {
            get => this.loadCapacity;
            set
            {
                if (value <= 0)
                {
                    throw new ArgumentException("Load capacity cannot be negative");
                }
                loadCapacity = value;
            }
        }


        public string LoadTruck(IFreight _freight)
        {
            string message;
            if (LoadCapacity >= _freight.TotalWeight())
            {
                this.freight = _freight;
                message = $"Truck can loaded Freight with weight {_freight.TotalWeight()}.";
            }
            else
            {
                message = $"Truck can't loaded Freight. The load is {_freight.TotalWeight() - LoadCapacity} kg heavier";
            }
            return message;
        }
    }
}
