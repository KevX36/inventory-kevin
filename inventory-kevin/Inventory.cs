using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace inventory_kevin
{
    internal class Inventory
    {
        private int _size;
        public InventorySlot[] _items;
        public Inventory(int size)
        {
            _size = size;

            _items = new InventorySlot[_size];
            for (int i = 0; i < _size; i++)
            {
                _items[i] = new InventorySlot(null);
            }
        }

        public bool AddItem(Item item)
        {
            ;
            for(int i = 0; i < _items.Length; i++)
            {
                
                if(item.GetType() == _items[i]._item.GetType() && item._stackable)
                {
                    _items[i]._amount++;
                    return true;
                }
                else if (_items[i]._item == null)
                {
                    _items[i] = new InventorySlot(item);

                    return true;
                }





            }




            return false;
        }
        public void RemoveItem(int index)
        {
            if (_items[index]._item != null)
            {
                if(_items[index]._item._stackable && _items[index]._amount > 1)
                {
                    _items[index]._amount--;
                }
                else
                {
                    _items[index]._item = null;
                    _items[index]._amount = 0;
                }
            }
        }
    }
}
