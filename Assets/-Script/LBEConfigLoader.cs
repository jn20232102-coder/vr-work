using UnityEngine;
using System.IO;

// 1. 对应 origin_offset.txt (保持不变，这个必须准)
[System.Serializable]
public class OriginOffsetData
{
    public float rw;
    public float rx;
    public float ry;
    public float rz;
    public float x;
    public float y;
    public float z;
}

public class LBEConfigLoader : MonoBehaviour
{
    public static LBEConfigLoader Instance;

    [Header("核心引用")]
    public Transform xrRigRoot; // 拖入 XR Rig

    [Header("手动设置：安全区尺寸 (米)")]
    // 这里直接填你之前说的房间大小，比如 X=5, Y=6
    public Vector2 roomSize = new Vector2(5, 5);

    [Header("自动读取到的校准数据 (只读)")]
    public OriginOffsetData offsetData;

    void Awake()
    {
        Instance = this;
    }

    void Start()
    {
        LoadAndCalibrate();
    }

    // --- 功能：只读取 origin_offset.txt 进行校准 ---
    public void LoadAndCalibrate()
    {
        string path = Path.Combine(Application.streamingAssetsPath, "origin_offset.txt");
        // 兼容 config.txt
        if (!File.Exists(path)) path = Path.Combine(Application.streamingAssetsPath, "config.txt");

        if (File.Exists(path))
        {
            try
            {
                string json = File.ReadAllText(path);
                offsetData = JsonUtility.FromJson<OriginOffsetData>(json);

                // 构造旋转 (rx, ry, rz, rw)
                Quaternion rotation = new Quaternion(offsetData.rx, offsetData.ry, offsetData.rz, offsetData.rw);
                // 构造位置
                Vector3 position = new Vector3(offsetData.x, offsetData.y, offsetData.z);

                // 直接应用
                xrRigRoot.localPosition = position;
                xrRigRoot.localRotation = rotation;

                Debug.Log($"<color=green>【LBE】原点校准成功！Pos:{position}</color>");
            }
            catch (System.Exception e) { Debug.LogError("校准文件解析错误: " + e.Message); }
        }
        else
        {
            Debug.LogError("警告：未找到 origin_offset.txt，请确保文件在 StreamingAssets 中！");
        }
    }

    // --- 功能：画出你刚才填的手动尺寸 ---
    void OnDrawGizmos()
    {
        Gizmos.color = Color.green;

        // 使用你手动填写的 roomSize 画框
        // 假设 (0,0,0) 是场地中心。如果不是，你可以手动移动这个 GameObject 来对齐模型
        Gizmos.DrawWireCube(transform.position, new Vector3(roomSize.x, 2.5f, roomSize.y));

        // 画一个箭头指示“正前方 Z+”
        Gizmos.color = Color.red;
        Gizmos.DrawLine(transform.position, transform.position + Vector3.forward * (roomSize.y / 2));
    }
}