using Skeleton;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AxeTests
{
    public interface IAxe
    {
        int Attackpoints { get; set; }
        int Durabilitypoints { get; set; }
        void Attack(Dummy target);
    }
}
