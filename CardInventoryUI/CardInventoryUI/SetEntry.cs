using MtgApiManager.Lib.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardInventoryUI
{
    public class SetEntry
    {
        public ISet _set;

        public SetEntry(ISet set)
        {
            _set = set;
        }
        public override string ToString()
        {
            return _set.Name;
        }
    }
}
