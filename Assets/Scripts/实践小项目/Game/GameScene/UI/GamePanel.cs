using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class GamePanel : BasePanel<GamePanel>
{
    //获取控件 关联场景上的 控件对象 之后好控制

    public CustomGUILabel labScore;
    public CustomGUILabel labTime;
    public CustomGUIButton btnQuit;
    public CustomGUIButton btnSetting;
    public CustomGUITexture texHP;

    //血条控件的宽
    public float hpw = 350;

    //用于记录玩家当前的分数
    [HideInInspector]
    public int nowScore = 0;

    [HideInInspector]
    public float nowTime = 0;
    private int time;

    // Start is called before the first frame update
    void Start()
    {
        //监听界面上的一些控件操作时间
        btnSetting.clickEvent += () =>
        {
            //目前没有设置面板 暂时空着
            //打开设置面板
            SettingPanel.Instance.ShowMe();

            //改变你时间 缩放值 为0就是时间暂停
            Time.timeScale = 0;
        };
        btnQuit.clickEvent += () =>
        {

            //返回我们的游戏界面
            //弹出一个确定退出的按钮
            QuitPanel.Instance.ShowMe();

            //改变你时间 缩放值 为0就是时间暂停
            Time.timeScale = 0;
        };
    }

    // Update is called once per frame
    void Update()
    {
        //通过帧间隔时间 进行累加 会比较准确
        nowTime += Time.deltaTime;

        //把秒转换为时 分 秒
        time = (int)nowTime;
        //默认是0，初始化为空方便拼接
        labTime.content.text = "";
        //得到 几个小时
        if (time / 3600 > 0)
        {
            labTime.content.text += time / 3600 + "时";
        }
        if (time % 3600 / 60 > 0 || labTime.content.text != "")
        {
            labTime.content.text += time % 3600 / 60 + "分";
        }
        labTime.content.text += time % 60 + "秒";
    }

    /// <summary>
    /// 提供给外部的加分方法
    /// </summary>
    /// <param name="score"></param>
    public void AddScore(int score)
    {
        nowScore += score;
        //更新界面显示
        labScore.content.text = nowScore.ToString();
    }
    /// <summary>
    /// 更新血条的方法
    /// </summary>
    /// <param name="maxHP"></param>
    /// <param name="HP"></param>
    public void UpdateHP(int maxHP, int HP)
    {
        texHP.guiPos.width = (float)HP / maxHP * hpw;
    }
}
