using UnityEngine;

public class Dragon : Monster
{
    public override int LootGold => 10;




    public void InitializeDragon(string name)
    {
        base.Init(name, 50, 15);
    }





    public override void Roar()
    {
        Debug.Log($"Dragon Ahrr!!!");
    }

    public override void Attack(Charecter target)
    {
        base.Attack(target);
        Debug.Log($"{Name} Fire Breath! deal {AttackPower} damage");

    }






    
}
