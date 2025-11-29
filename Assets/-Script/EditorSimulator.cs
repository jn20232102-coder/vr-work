using UnityEngine;

// 这个脚本只在Unity编辑器里生效，打包发布时会自动消失
// 所以不用担心会干扰VR手柄
#if UNITY_EDITOR

public class EditorSimulator : MonoBehaviour
{
    [Header("模拟参数")]
    public float moveSpeed = 3.0f;        // 移动速度
    public float mouseSensitivity = 2.0f; // 鼠标灵敏度

    private float xRotation = 0f;

    void Start()
    {
        // 运行后锁定鼠标到屏幕中心，按ESC解锁
        Cursor.lockState = CursorLockMode.Locked;
        Debug.Log("【模拟模式开启】WASD移动，鼠标转视角，ESC释放鼠标");
    }

    void Update()
    {
        // --- 1. 鼠标旋转 (保持不变) ---
        float mouseX = Input.GetAxis("Mouse X") * mouseSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * mouseSensitivity;

        xRotation -= mouseY;
        xRotation = Mathf.Clamp(xRotation, -90f, 90f);
        transform.localRotation = Quaternion.Euler(xRotation, transform.localEulerAngles.y + mouseX, 0f);

        // --- 2. 键盘移动 (修改为贴地模式) ---
        float x = Input.GetAxis("Horizontal");
        float z = Input.GetAxis("Vertical");

        // 获取相机指向的方向
        Vector3 forward = transform.forward;
        Vector3 right = transform.right;

        // 【关键修改】把 Y 轴数值强行归零，只保留水平方向
        forward.y = 0f;
        right.y = 0f;

        // 因为归零后向量长度变短了，需要重新标准化(Normalize)恢复长度
        forward.Normalize();
        right.Normalize();

        // 现在的 move 方向就是纯平面的了
        Vector3 move = right * x + forward * z;

        // 移动根节点
        transform.root.position += move * moveSpeed * Time.deltaTime;
    }
}
#endif