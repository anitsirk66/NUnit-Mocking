using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection.Metadata.Ecma335;
using System.Text;
using System.Threading.Tasks;
using System.Transactions;

namespace Zadacha_2
{
    public class Topping
    {
		private string type;

		public string Type
		{
			get { return type; }
			private set 
			{
				if (value != "meat" && value != "vegetables" && value != "cheese" && value != "sauce")
				{
					throw new ArgumentException("Cannot place on top of your pizza");

				}
				else
				{
					type = value;
				}
			}
		}


		private double weight;

		public double Weight
		{
			get { return weight; }
			private set 
			{
				if (value < 1 || value > 50)
				{
					throw new ArgumentException("Topping weight should be in the range [1..50].");
				}
				else
				{
					weight = value;
				}
			}
		}
		public Topping(string type, double weight)
		{
			Type = type;  Weight = weight;
		}

		public double Calories()
		{
			double calories = 2 * weight;
			if(type == "meat")
			{
				calories *= 1.2;
			}
			else if(type == "vegetables")
			{
				calories *= 0.8;
			}
			else if(type == "cheese")
			{
				calories *= 1.1;
			}
			else if(type =="sauce")
			{
				calories *= 0.9;
			}
			return calories;
		}

	}
}