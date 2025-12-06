using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Freelancer.Abstracts;
using Freelancer.Enums;
using TaskStatus = Freelancer.Enums.TaskStatus;

namespace Freelancer.Objects
{
    internal class Task
    {
        int id;
        Project project;
        string Title { get; set; }
        string Description { get; set; }
        TaskStatus status;

    }
}
