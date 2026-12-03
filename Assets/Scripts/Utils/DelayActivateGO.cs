using UnityEngine;

public class DelayActivateGO : MonoBehaviour
{
    [Header("Settings")]
    [SerializeField] bool m_activateOnStart = false;
    [SerializeField] float m_delayTime = 1f;
    [SerializeField] GameObject m_gameObject;

    [Header("Debug")]
    [SerializeField] float time;

    private void Start()
    {
        if (m_activateOnStart)
        {
            m_gameObject.SetActive(true);
            this.enabled = false;
        }
    }

    // Update is called once per frame
    void Update()
    {
        time += Time.deltaTime;

        if(time > m_delayTime)
        {
            this.enabled = false;
            m_gameObject.SetActive(true);
            time = 0f;
        }
    }
}
