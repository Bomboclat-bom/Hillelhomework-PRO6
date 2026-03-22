using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Hillelhomework_PRO6
{
    [AttributeUsage(AttributeTargets.Class)]
    public class TransactionInfoAttribute : Attribute
    {
        public string Author { get; }
        public string Version { get; }

        public TransactionInfoAttribute(string author, string version)
        {
            Author = author;
            Version = version;
        }
    }
}
