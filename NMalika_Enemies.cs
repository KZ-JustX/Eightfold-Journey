using System;
using System.Collections.Generic;


public enum Weakness
{
    Sword,
    Bow,
    Staff,
    Dagger,
    Axe,
    Polearm,
    Fire,
    Ice,
    Light,
    Dark
}

class Enemy
{
    public string Name;
    public int HP;
    public int MaxHP;
    public int ShieldPoints;
    public int MaxShieldPoints;
    public bool IsBroken = false;
    public int BrokenTurnsRemaining = 0;
    public int BrokenRoundsRemaining = 0;
    public bool HasActedBeforeBroken = false;

    public List<EnemySkill> Skills;
    public List<Weakness> Weaknesses;
    public List<Weakness> RevealedWeaknesses = new List<Weakness>();

    public Enemy(string name, int hp, int shieldPoints, List<EnemySkill> skills, List<Weakness> weaknesses)
    {
        Name = name;
        HP = hp;
        MaxHP = hp;
        ShieldPoints = shieldPoints;
        MaxShieldPoints = shieldPoints;
        Skills = skills;
        Weaknesses = weaknesses;
    }
}

class EnemySkill
{
    public string Name;
    public int Dmg;
    public int Chance;
    public int Hits;

    public EnemySkill(string name, int dmg, int chance, int hits)
    {
        Name = name;
        Dmg = dmg;
        Chance = chance;
        Hits = hits;
    }
}

class EnemyData
{
    public static List<Enemy> Enemies = new List<Enemy>
    {
        new Enemy("Porcupine", 700, 2, new List<EnemySkill> { new EnemySkill("phys1", 90, 100, 1) },
            new List<Weakness> { Weakness.Sword, Weakness.Bow, Weakness.Staff, Weakness.Dagger, Weakness.Axe }),
        new Enemy("Boar", 1100, 3,
            new List<EnemySkill>
            {
                new EnemySkill("phys1", 100, 50, 1),
                new EnemySkill("strongPhys1", 160, 25, 1),
                new EnemySkill("physAll", 65, 25, 1)
            },
            new List<Weakness> { Weakness.Sword, Weakness.Staff, Weakness.Dagger, Weakness.Axe }),
        new Enemy("Mountain Ape", 1600, 4,
            new List<EnemySkill>
            {
                new EnemySkill("phys1", 100, 40, 1),
                new EnemySkill("randomPhys3", 45, 35, 3),
                new EnemySkill("physAll", 65, 25, 1)
            },
            new List<Weakness> { Weakness.Light, Weakness.Ice, Weakness.Dagger, Weakness.Axe }),
        new Enemy("Giant Scorpion", 2000, 6,
            new List<EnemySkill>
            {
                new EnemySkill("phys1", 110, 40, 1),
                new EnemySkill("physAll", 65, 30, 1),
                new EnemySkill("midFire1", 130, 30, 1)
            },
            new List<Weakness> { Weakness.Sword, Weakness.Polearm, Weakness.Axe, Weakness.Ice }),
        new Enemy("High Wolf", 3000, 8,
            new List<EnemySkill>
            {
                new EnemySkill("phys1", 130, 40, 1),
                new EnemySkill("randomStrongPhys2", 130, 30, 2),
                new EnemySkill("midIceAll", 100, 30, 1)
            },
            new List<Weakness> { Weakness.Bow, Weakness.Staff, Weakness.Dagger })
    };
}