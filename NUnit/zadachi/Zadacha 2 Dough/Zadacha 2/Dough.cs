using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha_2
{
    public class Dough
    {
        private string flour;

        public string Flour
        {
            get { return flour; }
            private set
            {
                if (value != "White" && value != "Wholegrain")
                {
                    throw new ArgumentException("Invalid type of dough");
                }
                else
                {
                    flour = value;
                }
            }
        }

        private string backingTechnique;

        public string BackingTechnique
        {
            get { return backingTechnique; }
            private set
            {
                if (value != "Crispy" && value != "Chewy" & value != "Homemade")
                {
                    throw new ArgumentException("Invalid type of dough");
                }
                else
                {
                    backingTechnique = value;
                }
            }
        }

        private int weightInGrams;

        public int WeightInGrams
        {
            get { return weightInGrams; }
            private set
            {
                if (value < 1 || value > 200)
                {
                    throw new ArgumentException("Dough weight should be in the range [1..200].");
                }
                else
                {
                    weightInGrams = value;
                }
            }
        }

        public Dough(string flour, string tech, int grams)
        {
            Flour = flour;
            BackingTechnique = tech;
            WeightInGrams = grams;
        }
        public double CalculateCaloriesPerGram()
        {
            double calories = 2 * WeightInGrams;
            if (Flour == "White")
            {
                calories *= 1.5;
                if (BackingTechnique == "Crispy")
                {
                    calories *= 0.9;
                }
                else if (BackingTechnique == "Chewy")
                {
                    calories *= 1.1;
                }
                else if (BackingTechnique == "Homemade")
                {
                    calories *= 1.0;
                }
            }
            else if (Flour == "Wholegrain")
            {
                calories *= 1.0;
                if (BackingTechnique == "Crispy")
                {
                    calories *= 0.9;
                }
                else if (BackingTechnique == "Chewy")
                {
                    calories *= 1.1;
                }
                else if (BackingTechnique == "Homemade")
                {
                    calories *= 1.0;
                }
            }
            return calories;
        }
    }
}
