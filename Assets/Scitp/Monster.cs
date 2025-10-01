using UnityEngine;

/*public enum MonsterType // <-- PascalCase Same as Method
{
    Ore, //value = 0
    Goblin, // value = 1
    Dragon, // value =2
}*/


public abstract class Monster : Charecter
{
    //Attribute

    private bool monsterDefeated;



    //Abstract property
    public abstract int LootGold { get; }








    //Constructor (For create object)
    /*public void Init(MonsterType monsterType) 
    {
        switch (monsterType)
        {
            case MonsterType.Ore:
                base.Init("Ore", 30, 20);
                LootGold = 5;
                break;
                case MonsterType.Goblin:
                base.Init("Goblin", 10, 10);
                LootGold = 5;
                break;
                case MonsterType.Dragon:
                base.Init("Dragon", 15, 25);
                LootGold = 5;
                break;
        }
        monsterDefeated = false;
    }*/




    public override void showstate()
    {
        base .showstate();
        Debug.Log($"Name : {name} | Lootgold : {LootGold} ");
    }

    public abstract void Roar();


    public int DropReward()
    {
        return LootGold;
    }


    public override void Attack(Charecter target)
    {
        //base.Attack(target);
        target.TakeDamage(AttackPower);
        //Debug.Log($"Monster : {Name} bite the Hero {target.Name}");
    }

    public override void Attack(Charecter target, int bonusAttack)
    {
        int damage = (AttackPower * 2 + bonusAttack / 2);
        target.TakeDamage(AttackPower + bonusAttack);
        Debug.Log($"Monster : {Name} bite (Crit!) the Hero {target.Name}");
    }

    public override void OnDefeated()
    {
        throw new System.NotImplementedException();
    }
}