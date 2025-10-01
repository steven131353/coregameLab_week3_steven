using UnityEngine;

public class FollowBall : MonoBehaviour
{
    public Transform ball;        // 小球
    public Vector3 normalOffset;  // 正常跟随偏移
    public Vector3 startOffset;   // 开始时的远距离偏移
    public float smoothSpeed = 5f; // 跟随平滑速度
    public float introDuration = 3f; // 开场过渡时长（秒）

    private float timer = 0f;

    void LateUpdate()
    {
        if (ball == null) return;

        // 开场过渡
        if (timer < introDuration)
        {
            timer += Time.deltaTime;
            float t = Mathf.Clamp01(timer / introDuration);

            // 从 startOffset 插值到 normalOffset
            Vector3 currentOffset = Vector3.Lerp(startOffset, normalOffset, t);
            transform.position = Vector3.Lerp(transform.position, ball.position + currentOffset, Time.deltaTime * smoothSpeed);
        }
        else
        {
            // 正常跟随
            transform.position = Vector3.Lerp(transform.position, ball.position + normalOffset, Time.deltaTime * smoothSpeed);
        }

        transform.LookAt(ball);
    }
}
