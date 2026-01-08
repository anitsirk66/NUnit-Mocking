using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantProject
{
    public class Chef
    {
        public string Name { get; set; }
        public string Specialty { get; set; }
        public int ExperienceYears { get; set; }

        public Chef(string name, string specialty, int experienceYears)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be an empty string.");
            }
            if (string.IsNullOrWhiteSpace(specialty))
            {
                throw new ArgumentException("Specialty cannot be an empty string.");
            }
            if (experienceYears < 0)
            {
                throw new ArgumentException("Experience years must be non-negative.");
            }

            Name = name;
            Specialty = specialty;
            ExperienceYears = experienceYears;
        }

        public bool CanCookDish(string dishType)
        {
            if (Specialty.Equals(dishType))
            {
                return true;
            }
            if (ExperienceYears > 10)
            { 
                return true;
            }
            else
            {
                return false;
            };
        }

        public string DescribeChef()
        {
            return $"Chef {Name}, specialty: {Specialty}, years of experience: {ExperienceYears}.";
        }
    }
}
