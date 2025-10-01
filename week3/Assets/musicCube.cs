using UnityEngine;

public class MusicPlatform : MonoBehaviour
{
    public AudioClip musicClip; // 音频片段
    public float destroyDelay = 0f; // 平台消失延迟

    void OnCollisionEnter(Collision collision)
    {
        if (!collision.gameObject.CompareTag("Ball")) return;

        // 在物体当前位置播放音效，独立于Cube
        if (musicClip != null)
            AudioSource.PlayClipAtPoint(musicClip, transform.position);

        // 让平台消失
        if (destroyDelay <= 0f)
            gameObject.SetActive(false);
        else
            Invoke("Disappear", destroyDelay);
    }

    void Disappear()
    {
        gameObject.SetActive(false);
    }
}
