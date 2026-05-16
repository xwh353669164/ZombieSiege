using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class UIManager
{
    private static UIManager instance = new UIManager();
    public static UIManager Instance => instance;

    //存储面板的字典，用于隐藏面板时判断是否存在，避免删除报错，显示面板时会存入字典
    private Dictionary<string,BasePanel> panelDic = new Dictionary<string,BasePanel>();
    //存储canvas的变量，用于设置父对象
    private Transform canvasTrans;

    private UIManager()
    {
        //在此动态创建canvas，UIManager执行时会自动执行
        GameObject canvas = ResMgr.GetInstance().Load<GameObject>("UI/Canvas");
        canvasTrans = canvas.transform;
        //确保切换场景时也只存在一个canvas
        GameObject.DontDestroyOnLoad(canvas);
    }

    /// <summary>
    /// 显示面板
    /// </summary>
    /// <typeparam name="T">面板类名</typeparam>
    /// <returns></returns>
    public T ShowPanel<T>() where T : BasePanel//不用void，用T是为了方便外部得到使用
    {
        //此处要确保预设体名字和脚本名字一致
        string panelName = typeof(T).Name;

        if (panelDic.ContainsKey(panelName))
            return panelDic[panelName] as T;

        //根据面板名字，动态加载面板预设体，并实例化出来
        GameObject panelObj = ResMgr.GetInstance().Load<GameObject>("UI/" + panelName);
        //设置父对象，让panel在Canvas下显示出来
        panelObj.transform.SetParent(canvasTrans, false);

        //得到实例化面板上的脚本
        T panel = panelObj.GetComponent<T>();
        //加入字典
        panelDic.Add(panelName, panel);
        //执行显示逻辑，淡入
        panel.ShowMe();

        return panel;
    }
    /// <summary>
    /// 隐藏面板
    /// </summary>
    /// <typeparam name="T">面板类名</typeparam>
    public void HidePanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;

        if (panelDic.ContainsKey(panelName))
        {
            //得到面板上的脚本
            T panel = panelDic[panelName] as T;
            panel.HideMe(() =>
            {
                GameObject.Destroy(panel.gameObject);
                panelDic.Remove(panelName);
            });
        }
    }
    /// <summary>
    /// 获取面板
    /// </summary>
    /// <typeparam name="T">面板类名</typeparam>
    /// <returns></returns>
    public T GetPanel<T>() where T : BasePanel
    {
        string panelName = typeof(T).Name;

        if (panelDic.ContainsKey(panelName))
            return panelDic[panelName] as T;
        else
            return null;
    }
}
