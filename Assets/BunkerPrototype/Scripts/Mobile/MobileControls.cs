using UnityEngine;

public class MobileControls : MonoBehaviour
{
    public static MobileControls Instance { get; private set; }

    [Header("Look")]
    public float touchLookSensitivity = 0.1f;
    public float mouseLookSensitivity = 2.5f;
    public bool showOnDesktop = true;

    public Vector2 MoveInput { get; private set; }
    public bool Sprint { get; private set; }
    public bool InputLocked => lockCount > 0;

    public event System.Action OnInteract;
    public event System.Action OnToggleView;
    public event System.Action OnCycleQuality;

    private int lockCount;
    private int moveTouchId = -1;
    private int lookTouchId = -1;
    private Vector2 moveCenter;
    private Vector2 moveHandle;
    private Vector2 lookLast;
    private Vector2 lookAccum;
    private bool sprintToggle;

    private Texture2D ringTex;
    private Texture2D knobTex;
    private GUIStyle bigButton, smallButton;
    private bool stylesReady;

    private const int MouseId = 999;

    private void Awake()
    {
        Instance = this;
        Application.targetFrameRate = 60;
        QualitySettings.vSyncCount = 0;
        ringTex = MakeCircle(128, true);
        knobTex = MakeCircle(128, false);
    }

    public void PushLock() { lockCount++; }

    public void PopLock()
    {
        lockCount = Mathf.Max(0, lockCount - 1);
        if (lockCount == 0)
        {
            moveTouchId = -1;
            lookTouchId = -1;
            MoveInput = Vector2.zero;
        }
    }

    public Vector2 ConsumeLook()
    {
        Vector2 value = lookAccum;
        lookAccum = Vector2.zero;
        return value;
    }

    public void TriggerInteract() { if (OnInteract != null) OnInteract(); }
    public void TriggerToggleView() { if (OnToggleView != null) OnToggleView(); }
    public void TriggerCycleQuality() { if (OnCycleQuality != null) OnCycleQuality(); }

    private void Update()
    {
        if (Input.GetKeyDown(KeyCode.E)) TriggerInteract();
        if (Input.GetKeyDown(KeyCode.V)) TriggerToggleView();
        if (Input.GetKeyDown(KeyCode.Q)) TriggerCycleQuality();

        if (InputLocked)
        {
            MoveInput = Vector2.zero;
            lookAccum = Vector2.zero;
            return;
        }

        HandleTouch();
        HandleKeyboardAndMouse();
    }

    private void HandleTouch()
    {
        for (int i = 0; i < Input.touchCount; i++)
        {
            Touch touch = Input.GetTouch(i);
            Vector2 pos = touch.position;

            switch (touch.phase)
            {
                case TouchPhase.Began:
                    if (OverAnyButton(pos)) break;
                    if (moveTouchId == -1 && pos.x < Screen.width * 0.45f && pos.y < Screen.height * 0.65f)
                    {
                        moveTouchId = touch.fingerId;
                        moveCenter = pos;
                        moveHandle = pos;
                    }
                    else if (lookTouchId == -1)
                    {
                        lookTouchId = touch.fingerId;
                        lookLast = pos;
                    }
                    break;

                case TouchPhase.Moved:
                case TouchPhase.Stationary:
                    if (touch.fingerId == moveTouchId) UpdateJoystick(pos);
                    else if (touch.fingerId == lookTouchId)
                    {
                        lookAccum += (pos - lookLast) * touchLookSensitivity;
                        lookLast = pos;
                    }
                    break;

                case TouchPhase.Ended:
                case TouchPhase.Canceled:
                    if (touch.fingerId == moveTouchId) ReleaseJoystick();
                    if (touch.fingerId == lookTouchId) lookTouchId = -1;
                    break;
            }
        }
    }

    private void HandleKeyboardAndMouse()
    {
        Vector2 keyboard = new Vector2(Input.GetAxisRaw("Horizontal"), Input.GetAxisRaw("Vertical"));
        if (keyboard.sqrMagnitude > 0.01f) MoveInput = Vector2.ClampMagnitude(keyboard, 1f);
        else if (moveTouchId == -1) MoveInput = Vector2.zero;

        if (Input.GetKey(KeyCode.LeftShift)) Sprint = true;

        if (Input.GetMouseButton(1))
        {
            lookAccum += new Vector2(Input.GetAxis("Mouse X"), Input.GetAxis("Mouse Y")) * mouseLookSensitivity;
        }

        if (Input.touchCount == 0)
        {
            if (Input.GetMouseButtonDown(0))
            {
                Vector2 pos = Input.mousePosition;
                if (!OverAnyButton(pos))
                {
                    moveTouchId = MouseId;
                    moveCenter = pos;
                    moveHandle = pos;
                }
            }
            else if (Input.GetMouseButton(0) && moveTouchId == MouseId)
            {
                UpdateJoystick(Input.mousePosition);
            }
            else if (Input.GetMouseButtonUp(0) && moveTouchId == MouseId)
            {
                ReleaseJoystick();
            }
        }
    }

    private void UpdateJoystick(Vector2 pos)
    {
        float radius = JoyRadius;
        Vector2 offset = pos - moveCenter;
        if (offset.magnitude > radius)
        {
            moveCenter += offset.normalized * (offset.magnitude - radius);
            offset = offset.normalized * radius;
        }
        moveHandle = moveCenter + offset;
        MoveInput = offset / radius;
    }

    private void ReleaseJoystick()
    {
        moveTouchId = -1;
        MoveInput = Vector2.zero;
    }

    private float UiScale { get { return Mathf.Min(Screen.width, Screen.height) / 720f; } }
    private float JoyRadius { get { return 100f * UiScale; } }
    private float ButtonSize { get { return 84f * UiScale; } }

    private Rect InteractRect { get { float b = ButtonSize; float m = 28f * UiScale; return new Rect(Screen.width - b - m, Screen.height - b * 2f - m * 2f, b, b); } }
    private Rect ViewRect { get { float b = ButtonSize; float m = 28f * UiScale; return new Rect(Screen.width - b - m, Screen.height - b - m, b, b); } }
    private Rect SprintRect { get { float b = ButtonSize; float m = 28f * UiScale; return new Rect(Screen.width - b * 2f - m * 2f, Screen.height - b - m, b, b); } }
    private Rect QualityRect { get { float w = 170f * UiScale; float h = 54f * UiScale; float m = 18f * UiScale; return new Rect(Screen.width - w - m, m, w, h); } }

    private bool OverAnyButton(Vector2 screenPos)
    {
        return ToScreenRect(InteractRect).Contains(screenPos) || ToScreenRect(ViewRect).Contains(screenPos) ||
               ToScreenRect(SprintRect).Contains(screenPos) || ToScreenRect(QualityRect).Contains(screenPos);
    }

    private static Rect ToScreenRect(Rect guiRect)
    {
        return new Rect(guiRect.x, Screen.height - guiRect.yMax, guiRect.width, guiRect.height);
    }

    private void OnGUI()
    {
        if (!Application.isMobilePlatform && !showOnDesktop) return;
        EnsureStyles();

        if (moveTouchId != -1 && !InputLocked)
        {
            float r = JoyRadius;
            GUI.DrawTexture(new Rect(moveCenter.x - r, Screen.height - moveCenter.y - r, r * 2f, r * 2f), ringTex);
            float kr = r * 0.45f;
            GUI.DrawTexture(new Rect(moveHandle.x - kr, Screen.height - moveHandle.y - kr, kr * 2f, kr * 2f), knobTex);
        }

        GUI.enabled = !InputLocked;
        if (GUI.Button(InteractRect, "ДЕЙСТВ.", bigButton)) TriggerInteract();
        if (GUI.Button(ViewRect, "ВИД", bigButton)) TriggerToggleView();
        if (GUI.Button(SprintRect, sprintToggle ? "БЕГ ON" : "БЕГ", bigButton))
        {
            sprintToggle = !sprintToggle;
            Sprint = sprintToggle;
        }
        GUI.enabled = true;

        if (GUI.Button(QualityRect, "ГРАФИКА", smallButton)) TriggerCycleQuality();
    }

    private void EnsureStyles()
    {
        if (stylesReady) return;
        float s = UiScale;
        bigButton = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(22f * s), fontStyle = FontStyle.Bold };
        smallButton = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(22f * s) };
        stylesReady = true;
    }

    private static Texture2D MakeCircle(int size, bool ring)
    {
        var tex = new Texture2D(size, size, TextureFormat.RGBA32, false);
        float center = size * 0.5f;
        float radius = center - 2f;
        float ringWidth = size * 0.07f;

        for (int y = 0; y < size; y++)
        {
            for (int x = 0; x < size; x++)
            {
                float d = Vector2.Distance(new Vector2(x, y), new Vector2(center, center));
                float alpha = Mathf.Clamp01(radius - d);
                if (ring) alpha = Mathf.Min(alpha, Mathf.Clamp01(d - (radius - ringWidth)));
                tex.SetPixel(x, y, new Color(1f, 1f, 1f, alpha * 0.6f));
            }
        }
        tex.Apply();
        return tex;
    }
}
