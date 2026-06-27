using Unity.Collections;
using UnityEngine;

public class PlayerController : MonoBehaviour
{
    [SerializeField] InputManager input = null;

    [Header("---Movement---")]
    [Range(1, 250)][SerializeField] float movementSpeed = 30f;

    [Header("---Camera Control---")]
    [SerializeField] float cameraPitchSpeed = 10.0f;
    [SerializeField] float cameraRotationSpeed = 10.0f;
    [SerializeField] float playerLookLerpTime = 0.35f;
    public Transform playerCamera = null;

    [Header("---Headbob Control---")]
    [Range(1f, 10f)][SerializeField]float headbobSpeed = 10f;
    [Range(0f, 0.04f)][SerializeField] float headbobAmplitude = 0.04f;
    [SerializeField] bool headbobEnabled = true;

    Vector3 playerMovement = Vector3.zero;
    Vector3 playerLook = Vector3.zero;
    Vector3 previousPlayerLook = Vector3.zero;
    Rigidbody rb = null;
    float bobTimer;
    float cameraPitch = 0.0f;

    void Awake()
    {
        rb = GetComponent<Rigidbody>();
    }
    void Start()
    {
        if (rb == null)
        {
            Debug.Log("RigidBody not set");
            return;
        }
        if (playerCamera == null)
        {
            Debug.Log("Camera not set");
            return;
        }
        
        Cursor.lockState = CursorLockMode.Locked;
        Cursor.visible = false;
    }
    void FixedUpdate()
    {
        playerMovement = GetMovementInput();
        PlayerMoveInput();

        playerLook = GetLookInput();
        PlayerLook();
        MouseLook();

        HeadBob();

        rb.AddRelativeForce(playerMovement, ForceMode.Force);
    }
    Vector3 GetMovementInput()
    {
        return new Vector3(
            x: input.moveDirection.x,
            y: 0f,
            z: input.moveDirection.y);
    }
    void PlayerMoveInput()
    {
        playerMovement = new Vector3(
            x: playerMovement.x * movementSpeed * rb.mass,
            y: playerMovement.y,
            z: playerMovement.z * movementSpeed * rb.mass
        );
    }
    Vector3 GetLookInput()
    {
        previousPlayerLook = playerLook;
        playerLook = new Vector3(
            x: input.lookDirection.x,
            y: (input.invertMouseY ? -input.lookDirection.y : input.lookDirection.y),
            z: 0.0f
            );
        return Vector3.Lerp(previousPlayerLook, playerLook * Time.deltaTime, playerLookLerpTime);
    }
    void PlayerLook()
    {
        rb.rotation = Quaternion.Euler(
            x: 0.0f,
            y: rb.rotation.eulerAngles.y + (playerLook.x * cameraRotationSpeed),
            z: 0.0f
            );
    }
    void MouseLook()
    {
        Vector3 rotationValues = playerCamera.rotation.eulerAngles;
        cameraPitch += playerLook.y * cameraPitchSpeed;
        cameraPitch = Mathf.Clamp(cameraPitch, -85f, 85f);

        playerCamera.rotation = Quaternion.Euler(
            x: cameraPitch,
            y: rotationValues.y,
            z: rotationValues.z
            );
    }
     void HeadBob()
    {
        if (!headbobEnabled) return;
        if (input.MoveIsPressed)
        {
            bobTimer += Time.deltaTime * headbobSpeed;
            float bobOffset = Mathf.Sin(bobTimer) * headbobAmplitude;

            Vector3 offset = new Vector3(
                x: 0f,
                y: bobOffset,
                z: 0f
                );
            Vector3 finalPosition = playerCamera.localPosition;
            finalPosition.y +=  offset.y;
            playerCamera.localPosition = finalPosition;
        }
    }
}
