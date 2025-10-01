using UnityEngine;

public abstract class Charecter : MonoBehaviour //Abstract can't use to construct to
{
    //Attribute
    private string name;

    public string Name
    {
        get => name;
        set => name = string.IsNullOrEmpty(value) ? "Unknown Hero" : value;
    }

    protected int maxHealth = 100;
    public int Health { get;protected set; }


  

    private int gold;

    public int Gold
    {
        get => gold;
        set
        {
            if (value < 0) gold = 0;
            else if (value > 999) gold = 999;
            else gold = value;
        }
    }

    private int attackPower;
    public int AttackPower { get => attackPower; set { attackPower = value; } }

    public Weapon EquippedWeapon {  get; private set; }

    //Constructor (For create object)
    public void Init(string newName, int newHealth, int attack)
    {
        name = newName;
        Health = newHealth;
        AttackPower = attack;

    }



    //Method
    public void TakeDamage(int damage)
    {
        Health = Mathf.Clamp(Health - damage, 0, maxHealth);
        Debug.Log($"{Name} Take {damage} Damage! Current Health {Health}");

        //Health -= damage;
        /*Health -= damage;
        if (Health < 0)
        {
            Health = 0;
        }
        else if (Health > maxHealth) 
        {
            Health = maxHealth;
        }*/



    }




    public bool IsAlive()
    {
        return (Health > 0);

    }


    public virtual void showstate()
    {
        Debug.Log($"Name : {Name} | Health : {Health} | AttackPower : {attackPower}");
    }

    //Abstract Method
    public abstract void Attack(Charecter target);

    //Method Ovverloading
    public abstract void Attack(Charecter target, int bonusAttack);

    //Overloaded Attack with weapon
    public virtual void Attack(Charecter target, Weapon weapon)
    {
        if(weapon != null) //Check if hero/Monster have weapon equip
        {
            int damage = AttackPower + weapon.BonusDamage;
            target.TakeDamage(damage);
            Debug.Log($"{Name} use a {weapon.WeaponNAME} with Bonus " + 
                $"{weapon.BonusDamage} damage, Deal Total {damage} damage to {target.Name}.");
        }
    }

    public abstract void OnDefeated();


    public void EquipWeapon (Weapon weapon)
    {
        EquippedWeapon = weapon;
    }













































}
