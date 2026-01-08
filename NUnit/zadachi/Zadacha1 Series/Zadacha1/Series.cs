using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Zadacha1
{
    public class Series
    {
       
       private string title;
       private string productionHouse;
       private double price;

       public Series(string title, string productionHouse, double price)
       {
           Title = title;
           ProductionHouse = productionHouse;
           Price = price;
       }

       public string Title { get; set; }
       public string ProductionHouse { get; set; }
       public double Price { get; set; }

        public double NewPrice()
        {
            double result = Price;
            if (Title == "Thrones")
            {
                result = 0.5 * Price;

            }
            else if (Title == "Lucifer")
            {
                result = 0.6 * Price;
            }
            else if (Title == "Protector")
            {
                result = 0.7 * Price;
            }
            else if (Title == "TotalDrama")
            {
                result = 0.8 * Price;
            }
            else if (Title == "Area")
            {
                result = 0.9 * Price;
            }
            if (ProductionHouse == "Miramar")
            {
                result = result - 0.05 * Price;
            }
            return result;
        }
    }
}
