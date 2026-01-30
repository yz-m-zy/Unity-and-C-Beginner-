using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class PlayerBehavior : MonoBehaviour
{
    private Rigidbody _rb;
    private BoxCollider _col;
    private GameBehavior _gameManager;

    // Start is called before the first frame update
    void Start()
    {
        _rb = GetComponent<Rigidbody>();

        _col = GetComponent<BoxCollider>();

        _gameManager = GameObject.Find("GameManager").GetComponent<GameBehavior>();
    }


    public float moveSpeed = 10f;
    public float rotateSpeed = 75f;
    private float vInput;
    private float hInput;
    private bool jumpReq;
    private bool fire;
    // Update is called once per frame
    void Update()
    {
        vInput = Input.GetAxis("Vertical") * moveSpeed; //合成移动速度
        hInput = Input.GetAxis("Horizontal") * rotateSpeed; //合成旋转速度
        //this.transform.Translate(Vector3.forward * vInput * Time.deltaTime);
        //this.transform.Rotate(Vector3.up * hInput * Time.deltaTime);

        if (Input.GetKeyDown(KeyCode.Space)) //跳跃触发
        {
            jumpReq = true;
            playerJump();
        }

        if (Input.GetMouseButtonDown(0)) //射击触发
            fire = true;

    }

    public float jumpVelocity = 5f;
    public GameObject bullet;
    public float bulletSpeed = 100f;
    void FixedUpdate()
    {
        Vector3 rotation = Vector3.up * hInput;
        
        

        if (IsGrounded() && jumpReq)
        {
            _rb.AddForce(Vector3.up * jumpVelocity, ForceMode.Impulse);
            jumpReq = false;          // 清掉，防止下一物理帧再跳
        }

        //施加力，非运动学运动，物理运动
        Quaternion angleRot = Quaternion.Euler(rotation * Time.fixedDeltaTime);
        _rb.MovePosition(this.transform.position + this.transform.forward * vInput * Time.fixedDeltaTime);
        _rb.MoveRotation(_rb.rotation * angleRot);

        if(fire)
        {
            // 1. 取碰撞体几何中心
            Vector3 spawnPos = _col.bounds.center;

            // 2. 如果想让子弹从“方块脸”飞出去，再往前半个 Extents
            spawnPos += this.transform.forward * _col.bounds.extents.z;

            GameObject newBullet = Instantiate(bullet, spawnPos, this.transform.rotation) as GameObject; //创建子弹
            Rigidbody bulletRB = newBullet.GetComponent<Rigidbody>();
            bulletRB.velocity = this.transform.forward*bulletSpeed; //施加力
            fire = false;
        }

    }

    public float distanceToGround = 0.2f;
    public LayerMask groundLayer;
    /// <summary>
    /// 检测是否接触地面，防止无限跳跃
    /// </summary>
    /// <returns></returns>
    private bool IsGrounded()
    {
        Vector3 bottomCenter = _col.bounds.center;
        Vector3 colSize   = _col.bounds.size;
        bottomCenter.y = _col.bounds.min.y; //将方块位置降至地面
        Vector3 halfExt = new Vector3(colSize.x * 0.5f, distanceToGround, colSize.z * 0.5f); //最终绘制一个很扁的小方块，用于检测是否接触

        Vector3 center = _col.bounds.center;
        

        bool grounded = Physics.CheckBox(bottomCenter, halfExt, Quaternion.identity, groundLayer, QueryTriggerInteraction.Ignore);

        return grounded;
    }

    //玩家碰撞事件处理
    private void OnCollisionEnter(Collision collision)
    {
        if(collision.gameObject.name == "Enemy") //被敌人撞到后扣血
        {
            _gameManager.HP -= 1;
        }
    }

    public delegate void JumpingEvent(); //跳跃事件委托

    public event JumpingEvent playerJump; //跳跃事件订阅
}
