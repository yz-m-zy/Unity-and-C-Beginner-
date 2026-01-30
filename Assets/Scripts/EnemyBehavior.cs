using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.AI;

public class EnemyBehavior : MonoBehaviour
{

    //Enemy生命管理
    private int _lives = 10;
    public int EnemyLives
    {
        get { return _lives; }

        private set
        {
            _lives = value;

            if (_lives <= 0)
            {
                Destroy(this.gameObject);
                Debug.Log("Enemy down");
            }
        }
    }

    //游戏启动初始化
    public Transform player;
    private NavMeshAgent agent;
    private void Start()
    {
        player = GameObject.Find("Player").transform; //获取olayer对象
        agent = GetComponent<NavMeshAgent>(); //获取AI寻路组件

        InitializePatrolRoute(); //游戏启动时初始化巡逻路线

        MoveToNextPatrolLocation();//开始巡逻
    }

    private bool isChasingPlayer = false; //追踪变量

    private void Update()
    {
        if (!isChasingPlayer)
        {
            if (agent.remainingDistance < 0.25f && !agent.pathPending) //到达后前往下一个巡逻点
            {
                MoveToNextPatrolLocation();
            }
        }
        else
        {
            agent.destination = player.position; // 追击状态下持续更新玩家位置（玩家会动）
            //OnTriggerEnter更新玩家位置后，update还需持续更新，因为只触发一次，到达上一次触发位置会停止追踪
        }

    }

    //玩家进入enemy警戒范围后的触发事件
    private void OnTriggerEnter(Collider other)
    {
        //追踪事件处理
        if (other.name == "Player")
        {
            isChasingPlayer = true; // 退出追击状态，恢复巡逻
            agent.destination = player.position;
            Debug.Log("Player detected - attack!");
        }
    }


    // 玩家离开enemy警戒范围后的触发事件
    private void OnTriggerExit(Collider other)  
    {
        if (other.name == "Player")
        {
            isChasingPlayer = false;  //退出追击状态，恢复巡逻
            MoveToNextPatrolLocation();  //立即返回当前巡逻点，或继续前往下一个巡逻点
            Debug.Log("Player out of range, resume patrol");
        }
    }

    
    public List<Transform> locations;
    public Transform patrolRoute;
    /// <summary>
    /// 巡逻路线巡逻点添加
    /// </summary>
    void InitializePatrolRoute()
    {
        foreach (Transform child in patrolRoute)
        {
            locations.Add(child);
        }
    }


    private int locationIndex = 0;
    /// <summary>
    /// 遍历四个巡逻点
    /// </summary>
    void MoveToNextPatrolLocation()
    {
        if (locations.Count == 0) //没有巡逻点时保护
            return;

        agent.destination = locations[locationIndex].position;
        locationIndex = (locationIndex + 1) % locations.Count;
    }


    //enemy自身碰撞时的触发事件
    private void OnCollisionEnter(Collision collision)
    {
        //收到子弹攻击时的处理
        if (collision.gameObject.name == "Bullet(Clone)")
        {
            EnemyLives -= 1;
            Debug.Log("Critical hit!");
        }


        //与玩家的碰撞处理
        if (collision.gameObject.name == "Player")
        {
            isChasingPlayer = false; //碰撞一次后停止追踪，持续追踪会将玩家挤出地图
        }
    }

}
