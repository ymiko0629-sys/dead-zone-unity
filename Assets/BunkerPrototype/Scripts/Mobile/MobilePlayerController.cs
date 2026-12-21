using UnityEngine;

[RequireComponent(typeof(CharacterController))]
public class MobilePlayerController : MonoBehaviour
{
    [Header("Movement")]
    public float walkSpeed = 2.4f;
    public float runSpeed = 4.2f;
    public float gravity = -18f;
    public float lookSensitivityScale = 1f;

    [Header("Third person")]
    public float thirdPersonDistance = 2.6f;
    public float thirdPersonHeight = 1.75f;
    public float thirdPersonSmooth = 12f;

    public Camera firstPersonCamera;
    public Camera thirdPersonCamera;
    public GameObject playerVisual;
    public bool IsFirstPerson { get; private set; } = true;

    private CharacterController controller;
    private Transform headPivot;
    private float yaw;
    private float pitch;
    private float verticalSpeed;

    private void Awake()
    {
        controller = GetComponent<CharacterController>();
        yaw = transform.eulerAngles.y;
    }

    public void Configure(Camera fpCamera, Camera tpCamera, Transform head)
    {
        firstPersonCamera = fpCamera;
        thirdPersonCamera = tpCamera;
        headPivot = head;
        yaw = transform.eulerAngles.y;
        SetView(true);
    }

    private void Start()
    {
        if (MobileControls.Instance != null) MobileControls.Instance.OnToggleView += ToggleView;
    }

    private void OnDestroy()
    {
        if (MobileControls.Instance != null) MobileControls.Instance.OnToggleView -= ToggleView;
    }

    private void Update()
    {
        MobileControls controls = MobileControls.Instance;
        Vector2 move = controls != null ? controls.MoveInput : Vector2.zero;
        Vector2 look = controls != null ? controls.ConsumeLook() : Vector2.zero;
        bool sprint = controls != null && controls.Sprint;

        yaw += look.x * lookSensitivityScale;
        pitch = Mathf.Clamp(pitch - look.y * lookSensitivityScale, -80f, 80f);
        transform.rotation = Quaternion.Euler(0f, yaw, 0f);
        if (headPivot != null) headPivot.localRotation = Quaternion.Euler(pitch, 0f, 0f);

        Vector3 direction = Quaternion.Euler(0f, yaw, 0f) * new Vector3(move.x, 0f, move.y);
        float speed = sprint ? runSpeed : walkSpeed;

        if (controller.isGrounded && verticalSpeed < 0f) verticalSpeed = -2f;
        verticalSpeed += gravity * Time.deltaTime;

        controller.Move((direction * speed + Vector3.up * verticalSpeed) * Time.deltaTime);
    }

    private void LateUpdate()
    {
        if (!IsFirstPerson && thirdPersonCamera != null) UpdateThirdPersonCamera();
    }

    private void UpdateThirdPersonCamera()
    {
        Vector3 head = transform.position + Vector3.up * thirdPersonHeight;
        Quaternion orbit = Quaternion.Euler(pitch * 0.5f, yaw, 0f);
        Vector3 desired = head - orbit * Vector3.forward * thirdPersonDistance;

        Vector3 origin = transform.position + Vector3.up * 1.5f;
        Vector3 toDesired = desired - origin;
        RaycastHit hit;
        if (Physics.SphereCast(origin, 0.2f, toDesired.normalized, out hit, toDesired.magnitude))
        {
            desired = origin + toDesired.normalized * Mathf.Max(0.4f, hit.distance - 0.1f);
        }

        float t = 1f - Mathf.Exp(-thirdPersonSmooth * Time.deltaTime);
        thirdPersonCamera.transform.position = Vector3.Lerp(thirdPersonCamera.transform.position, desired, t);
        thirdPersonCamera.transform.LookAt(head);
    }

    public void ToggleView() { SetView(!IsFirstPerson); }

    public void SetView(bool firstPerson)
    {
        IsFirstPerson = firstPerson;
        if (playerVisual != null) playerVisual.SetActive(!firstPerson);
        if (firstPersonCamera != null) firstPersonCamera.enabled = firstPerson;
        if (thirdPersonCamera != null)
        {
            thirdPersonCamera.enabled = !firstPerson;
            if (!firstPerson)
            {
                thirdPersonCamera.transform.position = transform.position + Vector3.up * thirdPersonHeight - transform.forward * thirdPersonDistance;
            }
        }
    }
}
