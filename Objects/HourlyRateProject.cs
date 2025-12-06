using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Freelancer.Abstracts;

namespace Freelancer.Objects
{
    class HourlyRateProject : Project
    {
        public int HourlyRate { get; set; }
        public int EstimatedHours { get; set; }
        public override int CalculatePrice() => HourlyRate * EstimatedHours;
    }
}
