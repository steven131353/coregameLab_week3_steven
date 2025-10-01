using UnityEngine;

public class CameraSwitcher : MonoBehaviour
{
    [Header("指定要切换到的相机")]
    public Camera targetCamera;

    [Header("触发的物体Tag，比如Ball")]
    public string triggerTag = "cube";

    private void OnCollisionEnter(Collision collision)
    {
        if (collision.gameObject.CompareTag(triggerTag))
        {
            // 关闭当前主相机
            if (Camera.main != null)
                Camera.main.enabled = false;

            // 启用新的相机并设为主相机
            if (targetCamera != null)
            {
                targetCamera.enabled = true;
                targetCamera.tag = "MainCamera";
            }
        }
    }
}
