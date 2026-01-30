using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class ItemBehavior : MonoBehaviour
{
    public GameBehavior gameManager;

    private void Start()
    {
        gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();
    }

    //Item碰撞事件处理
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name == "Player") //玩家碰撞获得道具
        {
            Destroy(this.transform.parent.gameObject);
            Debug.Log("Item collected!");

            gameManager.Items += 1;
            gameManager.PrintLootReport();
        }
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
