using MtgApiManager.Lib.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardInventoryUI
{
    public class Inventory
    {
        Dictionary<string, InventoryEntry> _inventory = new Dictionary<string, InventoryEntry>();
        
        public Inventory() 
        {
        }
        public void AddCard(ICard card, int count, string location1, string location2)
        {
            if (_inventory.ContainsKey(card.Id))
            {
                //adding a card you already have?
            }
            else
            {
                _inventory.Add(card.Id, new InventoryEntry
                {
                    card = card,
                    ownedCount = count,
                    location1 = location1,
                    location2 = location2
                });
            }
        }
        public void RemoveCard(ICard card)
        {
            if (_inventory.ContainsKey(card.Id))
            {
                _inventory.Remove(card.Id);
            }
            else
            {
                //Removing card you dont have??
            }
        }
        public IEnumerable<InventoryEntry> Search(string name, string type, string text)
        {
            foreach(var entry in _inventory.Values) 
            {
                if (entry.card.Name.Contains(name, StringComparison.InvariantCultureIgnoreCase)
                    && (entry.card.Text == null || entry.card.Text.Contains(text, StringComparison.InvariantCultureIgnoreCase)))
                {
                    yield return entry;
                }
            }
        }

        public IEnumerable<ICard> All()
        {
            foreach (var entry in _inventory.Values)
            {
                yield return entry.card;
            }
        }
    }
}
