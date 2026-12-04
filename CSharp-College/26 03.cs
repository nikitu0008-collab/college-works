using System;
using System.Collections.Generic;

public struct Stats
{
    public int Health;
    public int Strength;
    public int Agility;

    public int IncreaseStrength(ref int value)
    {
        return Strength + value;
    }
}

public class Item
{
    public string Name;
    public int Power;
    private bool _isEquipped;

    public bool Equip()
    {
        _isEquipped = true;
        return _isEquipped;
    }
}

public class Character
{
    public string Name;
    public Stats CharacterStats;
    public List<Item> Inventory = new List<Item>();

    public void AddItem(Item item)
    {
        Inventory.Add(item);
    }

    public void Train()
    {
        CharacterStats.Strength += 5;
    }

    void EquipFirstItem()
    {
        if (Inventory.Count > 0)
            Inventory[0].Equip();
    }
}

class Program
{
    static void ModifyItem(ref Character character)
    {
        character.Inventory[0].Power += 5;
    }

    static void BoostStats(Character character)
    {
        character.CharacterStats.Strength += 10;
    }

    static void Main()
    {
        Character hero = new Character();
        hero.CharacterStats.Health = 100;
        hero.CharacterStats.Strength = 10;
        hero.CharacterStats.Agility = 15;

        Item sword = new Item() { Name = "sword", Power = 25 };
        Item shield = new Item() { Name = "shield", Power = 15 };

        hero.AddItem(sword);
        hero.AddItem(shield);

        BoostStats(hero);
        ModifyItem(ref hero);

        Console.WriteLine($"Сила героя: {hero.CharacterStats.Strength}");
        Console.WriteLine($"{hero.Inventory[0].Name}: сила {hero.Inventory[0].Power}");
    }
}
