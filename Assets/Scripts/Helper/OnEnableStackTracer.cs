using UnityEngine;

public class OnEnableStackTracer : MonoBehaviour
{
    void OnEnable()
    {
        //Logger.LogMessage("WTF");
    }

    public void PauseShit()
    {
        Debug.Break();
    }
}
