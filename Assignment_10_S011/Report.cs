using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Assignment_10_S011
{
    public class Report : IPrintable
    {
        public void Print()
        {
            Console.WriteLine("Printing report...");
        }
    }
}
