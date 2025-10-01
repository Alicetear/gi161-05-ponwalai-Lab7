using UnityEngine;

public class Goblin : Monster
{
    public override int LootGold => 5;

    public void InitializeGoblin(string name)
    {
        base.Init(name, 40, 8);
    }

    public override void Attack(Charecter target)
    {
        base.Attack(target);
        Debug.Log($"{Name} Quick stab deal {AttackPower} damage");

    }




    public override void Roar()
    {
        Debug.Log($"Goblin Roar!!!");
    }

    
}
