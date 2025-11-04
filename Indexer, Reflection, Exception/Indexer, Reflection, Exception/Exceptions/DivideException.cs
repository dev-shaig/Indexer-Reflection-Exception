using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Indexer__Reflection__Exception.Models
{
    public class DivideException : Exception
    {
        public DivideException(string message) : base(message)
        {
        }
    }
}
