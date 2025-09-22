using MtgApiManager.Lib.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardInventoryUI
{
    public class InventoryEntry
    {
        public ICard card;
        public int ownedCount;
        public string location1;
        public string location2;
    }
}
