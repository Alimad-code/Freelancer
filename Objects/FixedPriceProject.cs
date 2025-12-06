using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Freelancer.Abstracts;

namespace Freelancer.Objects
{
    class FixedPriceProject : Project
    {
        public int FixedPrice { get; set; }
        public override int CalculatePrice() => FixedPrice;
    }
}
