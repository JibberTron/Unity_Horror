using Unity.VisualScripting;
using UnityEditor.SearchService;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerController : MonoBehaviour
{
    [Range(0, 1)][SerializeField] float mouseSensitivity = 0.05f;
    [Range(1, 10)][SerializeField]float movementSpeed = 5f;
    [Range(1f, 10f)][SerializeField]float headbobSpeed = 10f;
    [Range(0.03f, 0.08f)][SerializeField] float headbobAmplitude = 0.08f;
    [SerializeField] bool headbobEnabled = true;
    [SerializeField] LayerMask ignoreLayer;
    public InputAction playerMovements;
    public InputAction playerLook;

    PlayerControls controls;
    Vector2 moveDirection = Vector2.zero;
    Vector3 basePosition = Vector3.zero;
    Rigidbody rb;
    Camera playerCamera;
    float yaw;
    float pitch;
    float bobTimer;
    bool isMoving;

    // TODO: fix starting camera pitch being -23ish to starting at 0
    // TODO: add .gitattributes for github
    void Awake()
    {
        controls = new PlayerControls();
        rb = GetComponent<Rigidbody>();
        playerCamera = GetComponentInChildren<Camera>();
    }
    void OnEnable()
    {
        playerMovements = controls.Player.Move;
        playerMovements.Enable();

        playerLook = controls.Player.Look;
        playerLook.Enable();
    }
    void OnDisable()
    {
        playerMovements.Disable();
        playerLook.Disable();
    }
    void Start()
    {
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;

        basePosition = playerCamera.transform.localPosition;
    }
    void Update()
    {
        Movement();
        MouseLook();
        HeadBob();
    }
    void FixedUpdate()
    {
        if (rb)
        {
            Vector3 velocity = rb.linearVelocity;
            Vector3 move = transform.forward * moveDirection.y * movementSpeed + transform.right * moveDirection.x * movementSpeed;
            Physics.Raycast(transform.position + Vector3.up * 0.5f, Vector3.down, out RaycastHit hit, 1.5f, ignoreLayer);
            float angle = Vector3.Angle(Vector3.up, hit.normal);
            if (angle < 45f)
            {
                move = Vector3.ProjectOnPlane(move, hit.normal);
            }
        
            rb.linearVelocity = new Vector3(move.x, velocity.y, move.z);

            isMoving = move.sqrMagnitude > 0.01f;
        }
    }
    void MouseLook()
    {
        Vector2 lookDirection = playerLook.ReadValue<Vector2>();

        yaw += lookDirection.x * mouseSensitivity;
        pitch -= lookDirection.y * mouseSensitivity;

        pitch = Mathf.Clamp(pitch, -85f, 85f);

        transform.localRotation = Quaternion.Euler(0f, yaw, 0f);

        if (!playerCamera) return;
        playerCamera.transform.localRotation = Quaternion.Euler(pitch, 0f, 0f);
        
    }
    void Movement()
    {
        moveDirection = playerMovements.ReadValue<Vector2>();
    }
     void HeadBob()
    {
        if (!headbobEnabled) return;
        if (isMoving)
        {
            bobTimer += Time.deltaTime * headbobSpeed;
            float bobOffset = Mathf.Sin(bobTimer) * headbobAmplitude;

            Vector3 offset = new Vector3(0f, bobOffset, 0f);
            Vector3 finalPosition = playerCamera.transform.localPosition;
            finalPosition.y = basePosition.y + offset.y;
            playerCamera.transform.localPosition = finalPosition;
        }
    }
}
