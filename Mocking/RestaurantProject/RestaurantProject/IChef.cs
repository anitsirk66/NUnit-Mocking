using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace RestaurantProject
{
    public interface IChef
    {
        string Name { get; set; }
        string Specialty { get; set; }
        int ExperienceYears { get; set; }

        bool CanCookDish(string dishType);
        string DescribeChef();
    }
}
