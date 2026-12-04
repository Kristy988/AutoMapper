using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class Target
    {
        public bool name { get; set; }
        public int num { get; set; }
        //public string[] lists { get; set; }
        public Dictionary<string, int> dict { get; set; }

        //public List<string> lists { get; set; }
        //public int class1 { get; set; }

    }
}
