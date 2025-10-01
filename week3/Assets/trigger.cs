using UnityEngine;

public class CameraTrigger : MonoBehaviour
{
    public Camera targetCamera; // 在 Inspector 里会出现这个字段

    private void OnTriggerEnter(Collider other)
    {
        if (!other.CompareTag("Ball")) return;

        // 关闭当前主相机
        if (Camera.main != null)
        {
            Camera.main.enabled = false;
        }

        // 启用新的相机并设为主相机
        targetCamera.enabled = true;
        targetCamera.tag = "MainCamera";
    }
}
