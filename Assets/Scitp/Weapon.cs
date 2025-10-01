using UnityEngine;

public class Weapon : MonoBehaviour
{
    public string WeaponNAME {  get; private set; }

    public int BonusDamage { get; private set; }

    public void InitWeapon (string weaponName, int weaponDamage)
    {
        WeaponNAME = weaponName;
        BonusDamage = weaponDamage;
    }
}
