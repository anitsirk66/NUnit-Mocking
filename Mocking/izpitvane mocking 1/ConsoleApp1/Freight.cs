using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace izpitvane_mocking_1
{
    public class Freight:IFreight
    {
        private string name;
        private double weight;
        private string materialPallet;
        private bool isStretching;

        public Freight(string name, double weight, string materialPallet, bool isStretching)
        {
            Name = name;
            Weight = weight;
            MaterialPallet = materialPallet;
            IsStretching = isStretching;
        }

        public string Name
        {
            get => this.name;
            set
            {
                if (value == string.Empty)
                {
                    throw new ArgumentException("Name cannot be empty");
                }
                name = value;
            }
        }
        public double Weight
        {
            get => this.weight;
            set
            {
                if (value < 0)
                {
                    throw new ArgumentException("Weight cannot be negative");
                }
                weight = value;
            }
        }
        public string MaterialPallet
        {
            get => this.materialPallet;
            set
            {
                if (value != "wood" && value != "plastic" && value != "metallic")
                {
                    throw new ArgumentException("The material must be wood, plastic or metal");
                }
                materialPallet = value;
            }
        }
        public bool IsStretching { get; set; }

        public string Material => throw new NotImplementedException();

        public double TotalWeight()
        {
            double total = 0;
            if (MaterialPallet == "wood")
            {
                total = Weight + Weight / 1000 * 15;
            }
            else if (MaterialPallet == "plastic")
            {
                total = Weight + Weight / 500 * 6;
            }
            else if (MaterialPallet == "metallic")
            {
                total = Weight + Weight / 1000 * 20;
            }
            if (IsStretching)
            {
                total += Weight * 0.005;
            }
            return total;
        }
    }
}
