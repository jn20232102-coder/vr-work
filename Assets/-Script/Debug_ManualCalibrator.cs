using UnityEngine;

public class RoomCalibrator : MonoBehaviour
{
    [Header("拖拽赋值")]
    public Transform xrRigRoot;  // 拖入 XR Rig 最顶层物体
    public Transform headCamera; // 拖入 Main Camera

    [Header("调试键")]
    public KeyCode calibrationKey = KeyCode.Space; // 默认按空格校准

    void Update()
    {
        // 按空格键，或者点鼠标左键
        if (Input.GetKeyDown(calibrationKey) || Input.GetMouseButtonDown(0))
        {
            PerformCalibration();
        }
    }

    public void PerformCalibration()
    {
        // 1. 简单粗暴：先把整个 XR Rig 归零
        xrRigRoot.position = Vector3.zero;
        xrRigRoot.rotation = Quaternion.identity;

        // 2. 计算玩家当前视角的水平朝向 (忽略抬头低头)
        Vector3 playerForward = headCamera.forward;
        playerForward.y = 0;
        playerForward.Normalize();

        // 3. 计算偏差角度：玩家朝向 和 Z轴正方向(0,0,1) 的夹角
        // 假设规定：校准时玩家必须面朝正北(Z轴正向)
        float angleError = Vector3.SignedAngle(Vector3.forward, playerForward, Vector3.up);

        // 4. 反向旋转 Rig 来抵消偏差
        xrRigRoot.Rotate(0, -angleError, 0);

        // 5. 位移补偿：把 Rig 移到玩家脚下相反的位置，让玩家显得在原点
        Vector3 posError = headCamera.position;
        posError.y = 0; // 不改变高度
        xrRigRoot.position -= posError;

        Debug.Log("【系统】空间校准完成！现在玩家位于虚拟原点。");
    }
}