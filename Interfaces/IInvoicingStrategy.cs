using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Freelancer.Abstracts;
using Freelancer.Objects;

namespace Freelancer.Interfaces
{
    internal interface IInvoicingStrategy
    {
        Invoice GenerateInvoice(Project project);
    }
}
