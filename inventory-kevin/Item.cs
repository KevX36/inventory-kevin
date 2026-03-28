using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace inventory_kevin
{
    internal abstract class Item
    {
        public string _discription {  get; }
        public bool _stackable { get;  }
        public int _value { get; }
        public Item(string des, bool stack, int value)
        {
            _discription = des;
            _stackable = stack;
            _value = value;
        }






    }
}
