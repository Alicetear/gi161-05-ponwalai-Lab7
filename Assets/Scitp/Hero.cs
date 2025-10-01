using UnityEngine;

public class Hero : Charecter
{


    public int Gold { get; protected set; }


    //Constructor (For create object)
    /*public void Init (string newName, int newHealth, int attack)
    {
        base.Init (newName, newHealth, attack);
        Gold = 0;
        
    }*/








    public  void Init(string newName, int newHealth, int attack)
    {
        base.Init(newName, newHealth, attack);
        Gold = 0;
    }





    public override void showstate()
    {
        base.showstate();
        Debug.Log($"Name : {Name} | Health : {Health} | Gold : {Gold} | IsAlive :  {IsAlive()}");
    }


    public void EarnGold(int lootGold)
    {
        Gold = Mathf.Clamp(Gold + lootGold, 0, 999);
            Debug.Log($"EarnGold : {Gold}");
    }

  public void Heal (int amount)
    {
        Health = Mathf.Clamp(Health + amount ,0,maxHealth);
        Debug.Log($"Hero {name} Heal : {amount} HP");
    }





    public override void Attack(Charecter target)
    {
        //base.Attack(target);
        target.TakeDamage(AttackPower);
        Debug.Log($"Hero : {Name} using Sword Attack {target.Name}");
        
    }

    public override void Attack(Charecter target, int bonusAttack)
    {
       int damage = AttackPower + bonusAttack;
        target.TakeDamage(damage);
       Debug.Log($"Hero : {Name} using special(Crit!) skill Attack {target.Name}");
    }

    public override void OnDefeated()
    {
        throw new System.NotImplementedException();
    }
}