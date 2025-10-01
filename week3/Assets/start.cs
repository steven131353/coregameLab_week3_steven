using UnityEngine;

public class PlatformDisappear : MonoBehaviour
{
    public GameObject platform; // 指向你的平台对象

    void Update()
    {
        if (Input.GetKeyDown(KeyCode.Space))
        {
            if (platform != null)
            {
                platform.SetActive(false); // 禁用平台，小球会掉下去
            }
        }
    }
}
