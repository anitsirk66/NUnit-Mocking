using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace izpitvane_mocking_1
{
    public  interface IFreight
    {
        string Name { get; }
        double Weight { get; }
        string Material { get; }
        bool IsStretching { get; }
        double TotalWeight();
    }
}
