using UnityEngine;
using UnityEngine.UI;

public class Timer : MonoBehaviour
{
    public static Timer instance;

    public Text timerText;

    float time = 0;
    bool isRunning = true;

    void Awake()
    {
        instance = this;
    }

    void Update()
    {
        if (isRunning)
        {
            time += Time.deltaTime;
        }

        if (timerText != null)
        {
            timerText.text = "Time : " + time.ToString("F2");
        }
    }

    public void StopTimer()
    {
        isRunning = false;
        Debug.Log("ゴールタイム：" + time.ToString("F2") + "秒");
    }
}