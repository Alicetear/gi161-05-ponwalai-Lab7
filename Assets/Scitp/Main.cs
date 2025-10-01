using Unity.VisualScripting;
using System.Collections.Generic;
using UnityEngine;

public class Main : MonoBehaviour
{
    public Hero hero1;
    public List<Monster> monsterPrefab;
    public List<Monster> monsters = new List<Monster>();
    public List<Weapon> weaponPrefabs;
    public Monster currentmonster;
    void Start()
    {
        hero1.Init("Yasuo", 50, 10);
        hero1.showstate();

        //Weapon
        Weapon Sword = Instantiate(weaponPrefabs[0], new Vector3(-3, -1, 0), Quaternion.identity);
        Weapon Axe = Instantiate(weaponPrefabs[0], new Vector3(-1, -1, 0), Quaternion.identity);

        //Initialize weapon
        Sword.InitWeapon("Sword", 8);
        Axe.InitWeapon("Axe", 10);




        /*SpawnMonster(MonsterType.Ore);
        SpawnMonster(MonsterType.Goblin);
        SpawnMonster(MonsterType.Dragon);*/





        //Dragon
        Monster dragonObj = Instantiate(monsterPrefab[0]);
        Dragon  dragonmonster = dragonObj.GetComponent<Dragon>();
        if (dragonmonster != null)
        {
            dragonmonster.InitializeDragon(" Big Dragon");
        }
        monsters.Add(dragonObj);
        
        
        //Goblin
        Monster goblinObj = Instantiate(monsterPrefab[1]);
        Goblin goblinMonster = goblinObj.GetComponent<Goblin>();
        if (goblinMonster != null) 
        {
            goblinMonster.InitializeGoblin("Little Goblin");
        }
        monsters.Add(goblinObj);


        //Ore
        Monster orcobj = Instantiate(monsterPrefab[2]);
        Ore oreMonster = orcobj.GetComponent<Ore>();
        if (oreMonster != null) 
        {
            oreMonster.InitializeOre("Medium Orc");
        }
        monsters.Add(orcobj);



        //Equip Weapon
        hero1.EquipWeapon(Sword);
        monsters[1].EquipWeapon(Axe); //Ore

        hero1.Attack(monsters[1], hero1.EquippedWeapon);
        monsters[1].Attack(hero1, monsters[1].EquippedWeapon);




        foreach (Monster m in monsters)
        {
            m.showstate();
            m.Roar();
            m.Attack(hero1);
        }









        //currentmonster = monsters[0];

        //Battle
        /*Debug.Log("\n--- Battle ---");
        hero1.Attack(currentmonster,10);
        currentmonster = monsters[0];
        hero1.showstate() ;
        currentmonster.showstate();
        currentmonster.Attack(hero1);
        hero1.Attack(currentmonster);
        Debug.Log($"{currentmonster.Name} is defeated!");
        hero1.EarnGold(currentmonster.LootGold);
        hero1.showstate();
        hero1.Heal(25);
        hero1.showstate();*/


       
    }






    /*public void SpawnMonster(MonsterType monsterType)
    {
        Monsters monsterPrefabs = monsterPrefab[(int)monsterType]; //Convert Enum value to list index
        Monsters monsterObject = Instantiate(monsterPrefabs);

        monsterObject.Init(monsterType);
        monsters.Add(monsterObject);
        
    }*/







}
