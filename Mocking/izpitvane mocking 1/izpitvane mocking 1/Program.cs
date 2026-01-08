using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace izpitvane_mocking_1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            try
            {
                Freight f = new Freight("fff", 10000, "wood", true);
                Truckk tr = new Truckk("TR5676", 10005);
                Console.WriteLine(tr.LoadTruck(f));
            }
            catch (Exception ex)
            {
                Console.WriteLine(ex.Message);
            }
        }
    }
}
