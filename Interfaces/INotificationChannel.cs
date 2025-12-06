using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Freelancer.Interfaces
{
    interface INotificationChannel
    {
        void Send(string target, string message);
    }
}
