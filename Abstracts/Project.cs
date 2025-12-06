using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Freelancer.Enums;
using Freelancer.Objects;

namespace Freelancer.Abstracts
{
    abstract class Project
    {
        public int id;
        public Client client;
        public string Name { get; set; }
        public string Description { get; set; }
        public ProjectStatus status;
        public abstract int CalculatePrice();
    }
}
