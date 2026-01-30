using System.Collections;
using System.Collections.Generic;
using UnityEngine;

//C#»ù´¡Óï·¨
public class Character
{

    public string name;
    public int exp = 0;
    public Character()
    {
        name = "Not assigned";
    }

    public Character(string name)
    {
        this.name = name;
    }

    public virtual void PrintStateInfo()
    {
        Debug.LogFormat("Hero: {0} - {1}exp", name, exp);
    }

    private void Reset()
    {
        this.name = "Not assigned";
        this.exp = 0;
    }

}

public struct Weapon
{

    public string name;
    public int damage;

    public Weapon(string name,int damage)
    {

        this.name = name;
        this.damage = damage;

    }
    
    public void PrintWeaponState()
    {
        Debug.LogFormat("Weapon: {0} - {1} DMB", name, damage);
    }
}

public class Paladin: Character
{
    public Weapon weapon;
    public Paladin(string name, Weapon weapon): base(name)
    {
        this.weapon = weapon;
    }

    public override void PrintStateInfo()
    {
        Debug.LogFormat("Hail {0} - take up your{1}!", name, weapon.name);
    }
}