using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantProject
{
    public class Restaurant
    {
        public string Name { get; private set; }
        public string CuisineType { get; private set; }
        private IChef Chef { get; set; }

        public Restaurant(string name, string cuisineType)
        {
            if (string.IsNullOrWhiteSpace(name))
            {
                throw new ArgumentException("Name cannot be an empty string.");
            }
            if (string.IsNullOrWhiteSpace(cuisineType))
            {
                throw new ArgumentException("Cuisine type cannot be an empty string.");
            }

            Name = name;
            CuisineType = cuisineType;
        }

        public string AssignChef(IChef chef)
        {
            if (chef.Specialty.Equals(CuisineType))
            {
                Chef = chef;
                return $"Chef {chef.Name} has been assigned to the {Name} restaurant.";
            }
            else
            {
                return $"Chef {chef.Name} cannot be assigned to the {Name} restaurant. Specialty mismatch.";
            }
        }

        public string PrepareDish(string dishType)
        {
            if (Chef == null)
            {
                return "No chef assigned to the restaurant.";
                
            }

            if (Chef.CanCookDish(dishType))
            {
                return $"The dish {dishType} has been successfully prepared by Chef {Chef.Name}.";
            }
            else
            {
                return $"The dish {dishType} cannot be prepared by Chef {Chef.Name}.";
            }
        }

        public string DescribeRestaurant()
        {
            string chefInfo;
            if (Chef == null)
            {
                chefInfo = "No chef assigned";
            }
            else
            {
                chefInfo = Chef.Name;
            }
            return $"Restaurant {Name}, cuisine type: {CuisineType}, chef: {chefInfo}.";
        }
    }
}
