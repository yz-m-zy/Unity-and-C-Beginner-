using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BulletBehavior : MonoBehaviour
{
    public float onscreenDelay = 3f;

    // Start is called before the first frame update
    void Start()
    {
        //3sºó´Ý»Ù×Óµ¯
        Destroy(this.gameObject, onscreenDelay);
    }

    
}
