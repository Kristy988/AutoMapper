using System;
using System.CodeDom;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace AutoMapper
{
    internal class Program
    {
        static void Main(string[] ba)
        {

            Dictionary<string, int> dicts = new Dictionary<string, int>();
            dicts.Add("1", 1);
            dicts.Add("2", 2);
            Source source = new Source();
            source.name = true;
            source.num = "2";
            source.dict = dicts;
            Target target = Mapper.Map<Source, Target>(source);
            Console.WriteLine(target.name);
            Console.WriteLine(target.num);
            foreach (var i in target.dict)
            {
                Console.WriteLine(i);
            }


            Console.ReadLine();
        }
    }
}
