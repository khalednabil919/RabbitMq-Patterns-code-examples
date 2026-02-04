using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Messages
{
    public class FirstDemoMessage
    {
        public string Title { get; set; }
        public string Content { get; set; }
        public string From { get; set; }
        public string To { get; set; }
    }
}
