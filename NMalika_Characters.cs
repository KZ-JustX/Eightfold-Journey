using System;
using System.Collections.Generic;


public enum EffectType
{
    Damage,
    AoEDamage,
    Heal,
    RestoreSP,
    Buff,
    Debuff,
    Steal
}

public enum StatType
{
    PhysicalAttack,
    Accuracy
}

class Character
{
    public string Name;
    public string Role;
    public string Desc;

    public int HP;
    public int MaxHP;
    public int SP;
    public int MaxSP;

    public bool IsDefending = false;

    public List<Skill> Skills;


    public Character(string name, string role, string desc, int maxhp, int maxsp, List<Skill> skills)
    {
        Name = name;
        Role = role;
        Desc = desc;
        HP = maxhp;
        MaxHP = maxhp;
        SP = maxsp;
        MaxSP = maxsp;
        Skills = skills;
    }
}

class Skill
{
    public string Name;
    public string Desc;
    public int Dmg;
    public int SPCost;
    public EffectType Effect;
    public StatType Stat;
    public int EffectValue;
    public int Duration;

    public Skill(string name, string desc, int dmg, int spCost, EffectType effect)
    {
        Name = name;
        Desc = desc;
        Dmg = dmg;
        SPCost = spCost;
        Effect = effect;
    }
}

class CharData
{
    public static List<Character> Chars = new List<Character>
    {
        new Character("Ochette",
            "Physical DPS / Summoner",
            "A cheerful young huntress beastling who travels the world in search of The Legends.\n\nHer bond with nature is her greatest strength.",
            750, 80,
            new List<Skill>
            {
                new Skill("Attack (axe)", "Deal 200 physical damage to 1 enemy", 200, 0, EffectType.Damage),
                new Skill("Provoke", "Summon a companion that deals 130 damage and reduces 1 shield point to 1 enemy", 130, 5, EffectType.Damage)
            }),
        new Character("Castti",
            "Healer / Support",
            "A compassionate apothecary suffering from memory loss.\n\nShe travels in search of her forgotten past while helping those in need.",
            850, 90,
            new List<Skill>
            {
                new Skill("Attack (axe)", "Deal 200 physical damage to 1 enemy", 200, 0, EffectType.Damage),
                new Skill("Vitality Brew", "Raise your party's physical attack by 15% for 3 turns", 0, 8, EffectType.Buff)
                {
                    Stat = StatType.PhysicalAttack,
                    EffectValue = 15,
                    Duration = 3
                },
                new Skill("Frailty Elixir", "Reduce all enemies' physical attack by 15% for 3 turns", 0, 8, EffectType.Debuff)
                {
                    Stat = StatType.PhysicalAttack,
                    EffectValue = 15,
                    Duration = 3
                },
                new Skill("Remedy", "Restore 150 HP to all party members", 150, 9, EffectType.Heal)
            }),
        new Character("Throne",
            "Elemental DPS / Support",
            "A skilled thief who dreams of escaping the criminal organization that controls her life.\n\nClever, cautious, and deadly.",
            750, 80,
            new List<Skill>
            {
                new Skill("Attack (dagger)", "Deal 110 physical damage to 1 enemy", 110, 0, EffectType.Damage),
                new Skill("Steal", "Steal a random item from 1 enemy", 0, 5, EffectType.Steal),
                new Skill("Darkest Night", "Deal 180 dark damage to 1 enemy", 180, 6, EffectType.Damage)
            }),
        new Character("Osvald",
            "Magic DPS / AoE",
            "A brilliant scholar who lost everything and seeks revenge.\n\nHis intelligence and mastery of elemental magic make him a formidable opponent.",
            700, 140,
            new List<Skill>
            {
                new Skill("Attack (staff)", "Deal 90 physical damage to 1 enemy", 90, 0, EffectType.Damage),
                new Skill("Fireball", "Deal 200 fire damage to all enemies", 200, 14, EffectType.AoEDamage),
                new Skill("Icewind", "Deal 200 ice damage to all enemies", 200, 14, EffectType.AoEDamage)
            }),
        new Character("Partitio",
            "Physical DPS / Support",
            "An optimistic merchant determined to rid the world of poverty.\n\nHis resourcefulness and generosity make him a valuable ally.",
            830, 90,
            new List<Skill>
            {
                new Skill("Attack (polearm)", "Deal 150 physical damage to 1 enemy", 150, 0, EffectType.Damage),
                new Skill("Arrow of Fortune", "Deal 270 physical damage to 1 enemy with a bow", 270, 12, EffectType.Damage),
                new Skill("Full Pockets", "Restore 25 SP to all allies", 0, 9, EffectType.RestoreSP)
            }),
        new Character("Agnea",
            "Support / Utility",
            "A bright and aspiring dancer who dreams of bringing happiness to people everywhere.\n\nHer charm inspires and empowers her allies.",
            730, 90,
            new List<Skill>
            {
                new Skill("Attack (dagger)", "Deal 110 physical damage to 1 enemy", 110, 0, EffectType.Damage),
                new Skill("Dance of Precision", "Raise your party's accuracy by 10%", 0, 7, EffectType.Buff)
                {
                    Stat = StatType.Accuracy,
                    EffectValue = 10,
                    Duration = 3
                },
                new Skill("Dance of Deception", "Reduce all enemies' accuracy by 20%", 0, 7, EffectType.Debuff)
                {
                    Stat = StatType.Accuracy,
                    EffectValue = 20,
                    Duration = 3
                }
            }),
        new Character("Temenos",
            "Elemental DPS / Healer",
            "A witty cleric with a sharp mind and a talent for investigation.\n\nHe questions everything, even the beliefs he is supposed to uphold.",
            730, 150,
            new List<Skill>
            {
                new Skill("Attack (staff)", "Deal 90 physical damage to 1 enemy", 90, 0, EffectType.Damage),
                new Skill("Heal Wounds", "Restore 300 HP to all party members", 300, 10, EffectType.Heal),
                new Skill("Holy Light", "Deal 200 light damage to 1 enemy", 200, 8, EffectType.Damage),
                new Skill("Luminescence", "Deal 180 light damage to all enemies", 180, 13, EffectType.AoEDamage)
            }),
        new Character("Hikari",
            "Physical DPS / Tank",
            "An honorable warrior prince who seeks to unite his divided homeland.\n\nHe fights for a future where his people can live in peace.",
            900, 80,
            new List<Skill>
            {
                new Skill("Attack (sword)", "Deal 180 physical damage to 1 enemy", 180, 0, EffectType.Damage),
                new Skill("Tenretsuzan", "Deal 400 physical damage to 1 enemy", 400, 15, EffectType.Damage),
                new Skill("Aggressive Thrust", "Deal 70 physical damage to random enemies 3 times", 70, 5, EffectType.Damage)
            }),
    };
}