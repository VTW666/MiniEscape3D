using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class FirstPersonController : MonoBehaviour
{
    public float moveSpeed = 4.2f;
    public float sprintSpeed = 6.5f;
    public float lookSensitivity = 0.12f;
    public float gravity = -20f;
    public float jumpHeight = 1.05f;

    private CharacterController controller;
    private Transform cameraRoot;
    private float pitch;
    private float verticalVelocity;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        Camera cam = GetComponentInChildren<Camera>();
        cameraRoot = cam != null ? cam.transform : null;
        LockCursor();
    }

    private void Update()
    {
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
