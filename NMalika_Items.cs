using System;
using System.Collections.Generic;

class Item
{
    public string Name;
    public string Desc;

    public int Amount;
    public int Restore;


    public Item(string name, string desc, int amount, int restore)
    {
        Name = name;
        Desc = desc;
        Amount = amount;
        Restore = restore;
    }


    public static List<Item> Items = new List<Item>
    {
        new Item("Heartfruit", "Restore 300 HP to one character", 15, 300),
        new Item("Moonberry", "Restore 45 SP to one character", 5, 45),
        new Item("Dawnseed", "Revive one fallen character", 5, 300)
    };
}

//class Weapon
//{
//    public string Name;
//    public int Dmg;

//    public Weapon(string name, int dmg)
//    {
//        Name = name;
//        Dmg = dmg;
//    }
//}

//class WeaponData
//{
//    public static Weapon Sword = new Weapon("Sword", 180);
//    public static Weapon Dagger = new Weapon("Dagger", 110);
//    public static Weapon Staff = new Weapon("Staff", 90);
//    public static Weapon Axe = new Weapon("Axe", 200);
//    public static Weapon Polearm = new Weapon("Polearm", 150);
//}