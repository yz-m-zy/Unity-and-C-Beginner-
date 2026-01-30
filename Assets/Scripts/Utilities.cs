using System.Collections;
using System.Collections.Generic;
using UnityEngine;

using UnityEngine.SceneManagement;

//工具类，重复代码整合
public static class Utilities
{

    public static int playerDeaths = 0;
    

    /// <summary>
    /// 重启游戏
    /// </summary>
    public static void RestarLevel()
    {

        SceneManager.LoadScene(0);
        Time.timeScale = 1.0f;

    }

    //函数重载
    public static bool RestarLevel(int scenceIndex)
    {
        if(scenceIndex < 0)
        {
            throw new System.ArgumentException("Scence index cannot be negative");
        }

        SceneManager.LoadScene(scenceIndex);
        Time.timeScale = 1.0f;

        Debug.Log("Player death:" + playerDeaths);
        string message = UpdateDeathCount(ref playerDeaths);
        Debug.Log("Player Death:" + playerDeaths);

        return true;
    }

    //更新死亡次数，参数引用传递
    public static string UpdateDeathCount(ref int countReference)
    {
        countReference += 1;
        return "Next time you'll be at number" + countReference;
    }
}
