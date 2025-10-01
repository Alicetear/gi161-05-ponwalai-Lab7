using UnityEngine;

public class Ore : Monster
{
    public override int LootGold => 6;

    public void InitializeOre(string name)
    {
        base.Init(name, 60, 15);
    }




    public override void Roar()
    {
        Debug.Log($"Ore khrrr!!!");
    }




    public override void Attack(Charecter target)
    {
        base.Attack(target);
        Debug.Log($"{Name} Punch, Deal {AttackPower} damage.");
    }








}
