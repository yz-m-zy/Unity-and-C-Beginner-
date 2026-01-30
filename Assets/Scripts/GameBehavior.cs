using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.SceneManagement;
using CustomExtensions;


public class GameBehavior : MonoBehaviour, IManager
{
    //IManager接口实现和C#语法练习 begin
    private string _state;

    public Stack<string> lootStack = new Stack<string>();

    public string State
    {
        get { return _state; }
        set { _state = value; }
    }

    void Start()
    {
        Initialize();

        InventoryList<string> inventoryList = new InventoryList<string>();
        inventoryList.SetItem("Potion");
        Debug.Log(inventoryList.item);
    }

    public void Initialize()
    {
        _state = "Manager initialized..";
        _state.FancyDebug();
        Debug.Log(_state);

        lootStack.Push("Sword of Doom");
        lootStack.Push("HP+");
        lootStack.Push("Golden Key");
        lootStack.Push("Winged Boot");
        lootStack.Push("Mythril Bracers");
        debug(_state);

        LogWithDelegate(debug);

        //玩家跳跃事件委托订阅
        GameObject player = GameObject.Find("Player");
        PlayerBehavior playerBehavior = player.GetComponent<PlayerBehavior>();
        playerBehavior.playerJump += HandlePlayerJump;
    }
    //end

    /// <summary>
    /// 跳跃事件订阅，只有日志打印
    /// </summary>
    public void HandlePlayerJump()
    {
        debug("Player has jumped...");
    }

    //委托语法 begin
    public delegate void DebugDelegate(string newText);
    public DebugDelegate debug = Print;
    public static void Print(string newText)
    {
        Debug.Log(newText);
    }

    public void LogWithDelegate(DebugDelegate del)
    {
        del("Delegating the debug task ...");
    }
    //end
    public void PrintLootReport() //栈语法
    {
        var currentItem = lootStack.Pop();

        var nextItem = lootStack.Peek();

        Debug.LogFormat("You got a {0}! You've got a good chance of finding a{1} next!", currentItem, nextItem);

        Debug.LogFormat("There are {0} random loot items waiting for you!", lootStack.Count);
    }


    //游戏UI界面 begin
    public string labelText = "collect all 4 items and win you freedom!"; //开始指引
    public int maxItems = 4;

    //玩家道具管理
    private int _itemsCollected = 0;
    public int Items
    {
        get { return _itemsCollected; }

        set 
        { 
            _itemsCollected = value;
            Debug.LogFormat("Items:{0}", _itemsCollected);

            if(_itemsCollected >= maxItems) //胜负判断
            {
                ShowGameOver("you've found all the items!", GameResult.Win); //胜利界面
            }
            else
            {
                labelText = "Item found, only" + (maxItems - _itemsCollected) + "more to go!";
            }
        }

        
    }

    //玩家生命值管理
    private int _playerHP = 3;
    public int HP
    {
        get { return _playerHP; }
        set
        {
            _playerHP = value;
            Debug.LogFormat("Lives:{0}", _playerHP);

            if(_playerHP <= 0)
            {
                ShowGameOver("You want another life with that?", GameResult.Loss); //失败界面
            }
            else
            {
                labelText = "Ouch... that's got hurt";
            }

        }
    }

    /// <summary>
    /// UI绘制
    /// </summary>
    void OnGUI()
    {
        GUI.Box(new Rect(20, 20, 150, 25), "Player Health:" + _playerHP); //显示玩家血量，左上角
        GUI.Box(new Rect(20, 50, 150, 25), "Items Collected:" + _itemsCollected); //显示收集数量，左上角
        GUI.Label(new Rect(Screen.width / 2 - 150, Screen.height - 50, 300, 50), labelText); //文本显示区域，屏幕中间正下方

        //胜利界面显示
        if(showWinScreen)
        {
            if(GUI.Button(new Rect(Screen.width/2 -100, Screen.height/2 -50, 200, 100),"YOU WON!")) //按键重开
            {
                Utilities.RestarLevel();
            }
        }

        //失败界面显示
        if(showLossScreen)
        {
            if(GUI.Button(new Rect(Screen.width/2 -100, Screen.height/2 -50,200, 100),"You lose..."))
            {

                try //异常处理实验
                {
                    Utilities.RestarLevel(-1);
                    debug("Level restarted successfully...");
                }
                catch(System.ArgumentException e)
                {
                    Utilities.RestarLevel(0);
                    debug("Reverting to scence 0;" + e.ToString());
                }
                finally
                {
                    debug("Restart handled...");
                }

                Utilities.RestarLevel(-1);
            }
        }
    }


    //胜负条件
    public bool showWinScreen = false;
    public bool showLossScreen = false;
    public enum GameResult { Win, Loss } //使用枚举，清晰明了
    /// <summary>
    /// 更新绘制胜负条件的参数，结果由OnGUI绘制（代码复用）
    /// </summary>
    /// <param name="message"></param> 想要显示的文本
    /// <param name="result"></param> 结果
    private void ShowGameOver(string message, GameResult result)
    {
        labelText = message;
        showWinScreen = (result == GameResult.Win);
        showLossScreen = (result == GameResult.Loss);
        Time.timeScale = 0f;
    }
}


