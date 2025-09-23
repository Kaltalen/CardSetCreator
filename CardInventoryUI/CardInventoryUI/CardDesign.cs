using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace CardInventoryUI
{
    public class CardDesign
    {
        string _number;
        string _name;
        string _slot;
        string _rarity;
        string _manaCost;
        string _type;
        string _powerToughness;
        string _notes;
        string _text;
        List<string> _tags;
        List<string> _colours;
        List<string> _archetypes;
        public string Number { get => _number; set => _number = value; }
        public string Name { get => _name; set => _name = value; }
        public string Slot { get => _slot; set => _slot = value; }
        public string Rarity { get => _rarity; set => _rarity = value; }
        public string ManaCost { get => _manaCost; set => _manaCost = value; }
        public string Type { get => _type; set => _type = value; }
        public string PowerToughness { get => _powerToughness; set => _powerToughness = value; }
        public string Notes { get => _notes; set => _notes = value; }
        public string Text { get => _text; set => _text = value; }
        public List<string> Tags { get => _tags; set => _tags = value; }
        public List<string> Colours { get => _colours; set => _colours = value; }
        public List<string> Archetypes { get => _archetypes; set => _archetypes = value; }
        public CardDesign(string number, string name, string slot, string rarity, string manaCost, string type, string powerToughness, string notes)
        {
            _number = number;
            _name = name;
            _slot = slot;
            _rarity = rarity;
            _manaCost = manaCost;
            _type = type;
            _powerToughness = powerToughness;
            _notes = notes;
            _text = notes;
            //AutoTag
            _tags = new List<string>();
            _colours = new List<string>();
            _archetypes = new List<string>();
            if (_type.Contains("Creature"))
            {
                _tags.Add("Creature");
            }
            else
            {
                _tags.Add("Non-Creature");
            }
            if (_type.Contains("Artifact"))
            {
                _tags.Add("Artifact");
            }
            if (_type.Contains("Predator") || _type.Contains("Yautja"))
            {
                _tags.Add("Predator");
                _archetypes.Add("Predator");
            }
            if (_type.Contains("Alien") || _type.Contains("Xenomorph"))
            {
                _tags.Add("Alien");
            }
            if (_type.Contains("Enchantment"))
            {
                _tags.Add("Enchantment");
            }
            if (_type.Contains("Instant"))
            {
                _tags.Add("Instant");
            }
            if (_type.Contains("Sorcery"))
            {
                _tags.Add("Sorcery");
            }
            if (_type.Contains("Planeswalker"))
            {
                _tags.Add("Planeswalker");
            }
            if (_type.Contains("Land"))
            {
                _tags.Add("Land");
            }
            if (_manaCost.Contains("W"))
            {
                _colours.Add("White");
            }
            if (_manaCost.Contains("U"))
            {
                _colours.Add("Blue");
            }
            if (_manaCost.Contains("B"))
            {
                _colours.Add("Black");
            }
            if (_manaCost.Contains("R"))
            {
                _colours.Add("Red");
            }
            if (_manaCost.Contains("G"))
            {
                _colours.Add("Green");
            }
            if (_colours.Count == 0)
            {
                _colours.Add("Colourless");
            }
        }

        public CardDesign(string number, string name, string slot, string rarity, string manaCost, string type, string powerToughness, string notes, string text, List<string> tags, List<string> colours, List<string> archetypes)
        {
            _number = number;
            _name = name;
            _slot = slot;
            _rarity = rarity;
            _manaCost = manaCost;
            _type = type;
            _powerToughness = powerToughness;
            _notes = notes;
            _text = text;
            _tags = tags;
            _colours = colours;
            _archetypes = archetypes;
        }

        public override string ToString()
        {
            return $"{_number},{_name},{_slot},{_rarity},{_manaCost},{_type},{_powerToughness},{_notes},{_text},\"{string.Join(",", _tags)}\",\"{string.Join(",", _colours)}\",\"{string.Join(",", _archetypes)}\"";
        }
    }
}
