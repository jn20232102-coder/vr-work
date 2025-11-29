using UnityEngine;
using UnityEngine.Events; // 必须引用这个！

public class StoryTrigger : MonoBehaviour
{
    [Header("设置")]
    [Tooltip("勾选后，触发一次就失效 (剧情点通常都要勾选)")]
    public bool triggerOnce = true;

    [Tooltip("调试模式：勾选后会在Game窗口画出红框，方便你看位置")]
    public bool showDebugBox = true;

    [Space(10)]
    [Header("【事件列表】在这里点 + 号添加逻辑")]
    public UnityEvent onPlayerEnter; // 玩家走进圈
    // public UnityEvent onPlayerExit; // 玩家走出圈 (如果有需要可以解开注释)

    private bool hasTriggered = false;
    private BoxCollider boxCol;

    void Start()
    {
        boxCol = GetComponent<BoxCollider>();
    }

    private void OnTriggerEnter(Collider other)
    {
        // 如果已经触发过且设为一次性，直接返回
        if (triggerOnce && hasTriggered) return;

        // 关键判定：只有撞到的是"Player"才算数
        if (other.CompareTag("Player"))
        {
            Debug.Log($"剧情触发: {gameObject.name}");

            // 执行列表里所有的操作
            onPlayerEnter.Invoke();

            hasTriggered = true;

            // 触发完如果不需要了，可以关掉碰撞体省性能
            if (triggerOnce) GetComponent<Collider>().enabled = false;
        }
    }

    // 辅助画线：让你在编辑场景时能看到透明的触发框
    void OnDrawGizmos()
    {
        if (showDebugBox)
        {
            Gizmos.color = new Color(1, 0, 0, 0.3f); // 半透明红
            // 自动匹配BoxCollider的大小
            BoxCollider col = GetComponent<BoxCollider>();
            if (col != null)
            {
                // 修正Gizmo绘制矩阵，使其跟随物体的旋转和缩放
                Gizmos.matrix = transform.localToWorldMatrix;
                Gizmos.DrawCube(col.center, col.size);
            }
        }
    }
}