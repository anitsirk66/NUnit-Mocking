using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ApplianceProject
{
        public class ApplianceStore
        {
            public string Code { get; set; }
            public string Name { get; set; }
            public List<Appliance> Appliances { get; set; } = new List<Appliance>();

            public ApplianceStore(string code, string name)
            {
                Code = code;
                Name = name;
            }

            public void AddAppliance(Appliance appliance)
            {
                Appliances.Add(appliance);
            }

            public void RemoveAppliance(string code)
            {
                Appliances.RemoveAll(a => a.Code == code);
            }

            public List<Appliance> SearchByType(string type)
            {
                return Appliances.Where(a => a.Type==type).ToList();
            }

            public decimal CalculateTotalPrice()
            {
                return Appliances.Sum(a => a.Price * a.Quantity);
            }

            public List<Appliance> GetOutOfStockAppliances()
            {
                return Appliances.Where(a => a.Quantity == 0).ToList();
            }

            public List<Appliance> SearchByManufacturer(string manufacturer)
            {
                return Appliances.Where(a => a.Manufacturer == manufacturer).ToList();
            }

            public List<Appliance> GetTop3ByEfficiency(string type)
            {
                return Appliances
                    .Where(a => a.Type == type)
                    .OrderBy(a => a.CalculateEnergyEfficiency())
                    .Take(3)
                    .ToList();
            }

            
        }

    }

