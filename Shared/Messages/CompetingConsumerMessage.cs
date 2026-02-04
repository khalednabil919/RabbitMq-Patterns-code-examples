using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace Shared.Messages
{
    public class CompetingConsumerMessage
    {
        public int Id { get; set; }
        public string Content { get; set; }
    }
}
