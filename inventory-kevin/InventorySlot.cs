using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_kevin
{
    internal class InventorySlot
    {
        public Item _item;
        public int _amount= 0;
        public InventorySlot(Item item)
        {
            _item = item;
        }
            


    }
}
