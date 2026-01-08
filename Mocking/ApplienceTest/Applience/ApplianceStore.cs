using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Applience
{
    public class ApplianceStore
    {
        public string Code { get; set; }
        public string Name { get; set; }
        public List<Applience> Appliances { get; set; } = new List<Applience>();

        public ApplianceStore(string code, string name)
        {
            Code = code;
            Name = name;
        }

        public void AddAppliance(Applience appliance)
        {
            Appliances.Add(appliance);
        }

        public void RemoveAppliance(string code)
        {
            Appliances.RemoveAll(a => a.Code == code);
        }

        public List<Applience> SearchByType(string type)
        {
            return Appliances.Where(a => a.Type == type).ToList();
        }


        public decimal CalculateTotalPrice()
        {
            return Appliances.Sum(a => a.Price * a.Quantity);
        }

        public List<Applience> GetOutOfStockAppliances()
        {
            return Appliances.Where(a => a.Quantity == 0).ToList();
        }

        public List<Applience> SearchByManufacturer(string manufacturer)
        {
            return Appliances.Where(a => a.Manufacturer == manufacturer).ToList();
        }

        public List<Applience> GetTop3ByEfficiency(string type)
        {
            return Appliances
                .Where(a => a.Type == type)
                .OrderBy(a => a.CalculateEnergyEfficiency())
                .Take(3)
                .ToList();
        }
    }
}
