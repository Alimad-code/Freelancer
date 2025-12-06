using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Freelancer.Objects
{
    internal class Client
    {
        readonly int id;
        string Name {  get; set; }
        ContactInfo contact;
        string Notes { get; set; }
    }
}
