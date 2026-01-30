using JetBrains.Annotations;
using Palmmedia.ReportGenerator.Core.Reporting.Builders;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.TextCore.Text;


//»ù´¡Óï·¨Á·Ï°
public class LearningCurve : MonoBehaviour
{
    public int currentGold = 50;

    private Transform camTransform;
    public GameObject directionLight;
    private Transform lightTransform;

    // Start is called before the first frame update
    void Start()
    {
        Character hero = new Character();
        Character hero2 = hero;
        
        hero.PrintStateInfo();
        hero2.PrintStateInfo();

        Character heroine = new Character("Agatha");
        heroine.PrintStateInfo();

        Weapon huntingBow = new Weapon("HuntingBow", 105);
        Weapon warBow = huntingBow;
        warBow.name = "war Bow";
        warBow.damage = 155;
        warBow.PrintWeaponState();
        Paladin knight = new Paladin("Arthur", huntingBow);
        knight.PrintStateInfo();

        camTransform = this.GetComponent<Transform>();
        Debug.Log(camTransform.localPosition);
        lightTransform = GameObject.Find("ctional Lightight").GetComponent<Transform>();
        Debug.Log(lightTransform.localPosition);
    }


    // Update is called once per frame
    void Update()
    {
        
    }
}
