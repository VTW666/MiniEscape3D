using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    public float moveSpeed = 4.2f;
    public float sprintSpeed = 6.5f;
    public float lookSensitivity = 0.28f;
    public float gravity = -20f;
    public float jumpHeight = 1.05f;

    private const float LegacySensitivity = 0.12f;
    private const float MinSensitivity = 0.05f;
    private const float MaxSensitivity = 0.80f;
    private const float SensitivityStep = 0.02f;

    private CharacterController controller;
    private Transform cameraRoot;
    private float pitch;
    private float verticalVelocity;
    private float sensitivityHintUntil;

    private void Awake()
    {
        // 旧场景里序列化的默认灵敏度偏低，运行时自动升级一次；
        // 用户之后自己调过的值不会受影响。
        if (Mathf.Approximately(lookSensitivity, LegacySensitivity))
            lookSensitivity = 0.28f;

        controller = GetComponent<CharacterController>();
        Camera cam = GetComponentInChildren<Camera>();
        cameraRoot = cam != null ? cam.transform : null;
        LockCursor();
    }

    private void Update()
    {
        // 按 [ 降低 / ] 提高视角灵敏度，屏幕右上角会短暂显示当前数值。
        if (Input.GetKeyDown(KeyCode.LeftBracket))
        {
            lookSensitivity = Mathf.Max(MinSensitivity, lookSensitivity - SensitivityStep);
            sensitivityHintUntil = Time.unscaledTime + 1.5f;
        }
        if (Input.GetKeyDown(KeyCode.RightBracket))
        {
            lookSensitivity = Mathf.Min(MaxSensitivity, lookSensitivity + SensitivityStep);
            sensitivityHintUntil = Time.unscaledTime + 1.5f;
        }

        MiniEscapeGame game = MiniEscapeGame.Instance;
        if (game != null && game.InputBlocked)
            return;

        float horizontal = Input.GetAxis("Horizontal");
        float vertical = Input.GetAxis("Vertical");
        Vector3 move = transform.right * horizontal + transform.forward * vertical;
        float speed = Input.GetKey(KeyCode.LeftShift) ? sprintSpeed : moveSpeed;

        if (controller.isGrounded && verticalVelocity < 0f)
            verticalVelocity = -2f;

        verticalVelocity += gravity * Time.deltaTime;
        if (controller.isGrounded && Input.GetButtonDown("Jump"))
            verticalVelocity = Mathf.Sqrt(jumpHeight * -2f * gravity);

        controller.Move((move * speed + Vector3.up * verticalVelocity) * Time.deltaTime);

        float mouseX = Input.GetAxis("Mouse X") * lookSensitivity;
        float mouseY = Input.GetAxis("Mouse Y") * lookSensitivity;
        transform.Rotate(0f, mouseX, 0f);
        pitch = Mathf.Clamp(pitch - mouseY, -80f, 80f);
        if (cameraRoot != null)
            cameraRoot.localEulerAngles = new Vector3(pitch, 0f, 0f);
    }

    private void OnGUI()
    {
        if (Time.unscaledTime > sensitivityHintUntil) return;
        GUIStyle style = new GUIStyle(GUI.skin.label);
        style.fontSize = 14;
        style.normal.textColor = Color.white;
        GUI.Label(new Rect(Screen.width - 250f, 12f, 240f, 30f),
            "Look sensitivity: " + lookSensitivity.ToString("0.00") + "   [ / ]", style);
    }

    public void LockCursor()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }

    public void UnlockCursor()
    {
        Cursor.lockState = CursorLockMode.None;
        Cursor.visible = true;
    }
}
