using UnityEngine;

public class PlayerInteractor : MonoBehaviour
{
    public Camera eyeCamera;
    public float searchRadius = 3f;
    public float maxViewAngle = 75f;

    public Interactable Current { get; private set; }
    public Interactable OpenPanel { get; private set; }
    public System.Action<Interactable> OnInteracted;
    public System.Func<Interactable, bool> CustomInteraction;

    private readonly Collider[] hits = new Collider[48];
    private MobileControls controls;
    private GUIStyle titleStyle, bodyStyle, buttonStyle, hintStyle;
    private Texture2D panelTex;
    private bool stylesReady;

    private void Start()
    {
        controls = MobileControls.Instance;
        if (controls != null) controls.OnInteract += TryInteract;
        panelTex = MakeSolidTexture(new Color(0.05f, 0.06f, 0.06f, 0.92f));
    }

    private void OnDestroy()
    {
        if (controls != null) controls.OnInteract -= TryInteract;
    }

    private void Update()
    {
        if (OpenPanel != null)
        {
            Current = null;
            return;
        }
        Current = FindBest();
    }

    private Interactable FindBest()
    {
        Vector3 eye = eyeCamera != null ? eyeCamera.transform.position : transform.position + Vector3.up * 1.6f;
        Vector3 forward = eyeCamera != null ? eyeCamera.transform.forward : transform.forward;

        int count = Physics.OverlapSphereNonAlloc(eye, searchRadius, hits, ~0, QueryTriggerInteraction.Collide);
        Interactable best = null;
        float bestScore = float.MaxValue;

        for (int i = 0; i < count; i++)
        {
            Collider col = hits[i];
            if (col == null) continue;
            Interactable target = col.GetComponentInParent<Interactable>();
            if (target == null) continue;

            Vector3 toCenter = col.bounds.center - eye;
            float angle = Vector3.Angle(forward, toCenter);
            if (angle > maxViewAngle) continue;

            float distance = Vector3.Distance(col.ClosestPoint(eye), eye);
            if (distance > target.maxDistance) continue;

            float score = distance + angle * 0.005f;
            if (score < bestScore)
            {
                bestScore = score;
                best = target;
            }
        }
        return best;
    }

    private void TryInteract()
    {
        if (OpenPanel != null)
        {
            ClosePanel();
            return;
        }
        if (Current == null) return;

        if (CustomInteraction != null && CustomInteraction(Current)) return;

        OpenPanel = Current;
        if (controls != null) controls.PushLock();
        if (OnInteracted != null) OnInteracted(Current);
    }

    public void ClosePanel()
    {
        if (OpenPanel == null) return;
        OpenPanel = null;
        if (controls != null) controls.PopLock();
    }

    private void OnGUI()
    {
        EnsureStyles();
        float s = Mathf.Min(Screen.width, Screen.height) / 720f;

        if (OpenPanel == null && Current != null)
        {
            string hint = Current.action + ": " + Current.title + "\n[E] или кнопка «ДЕЙСТВ.»";
            var rect = new Rect(Screen.width * 0.5f - 300f * s, Screen.height * 0.66f, 600f * s, 96f * s);
            GUI.DrawTexture(rect, panelTex);
            GUI.Label(rect, hint, hintStyle);
        }

        if (OpenPanel != null)
        {
            float w = Mathf.Min(Screen.width * 0.88f, 760f * s);
            float h = Mathf.Min(Screen.height * 0.6f, 500f * s);
            var rect = new Rect((Screen.width - w) * 0.5f, (Screen.height - h) * 0.5f, w, h);
            GUI.DrawTexture(rect, panelTex);

            GUILayout.BeginArea(new Rect(rect.x + 32f * s, rect.y + 26f * s, w - 64f * s, h - 52f * s));
            GUILayout.Label(OpenPanel.title, titleStyle);
            GUILayout.Space(14f * s);
            GUILayout.Label(OpenPanel.description, bodyStyle);
            GUILayout.FlexibleSpace();
            if (GUILayout.Button("Закрыть", buttonStyle, GUILayout.Height(68f * s)))
            {
                ClosePanel();
            }
            GUILayout.EndArea();
        }
    }

    private void EnsureStyles()
    {
        if (stylesReady) return;
        float s = Mathf.Min(Screen.width, Screen.height) / 720f;

        titleStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(40f * s), fontStyle = FontStyle.Bold, normal = { textColor = new Color(0.95f, 0.8f, 0.5f) } };
        bodyStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(28f * s), wordWrap = true, normal = { textColor = new Color(0.85f, 0.88f, 0.85f) } };
        hintStyle = new GUIStyle(GUI.skin.label) { fontSize = Mathf.RoundToInt(26f * s), alignment = TextAnchor.MiddleCenter, normal = { textColor = new Color(0.9f, 0.9f, 0.8f) } };
        buttonStyle = new GUIStyle(GUI.skin.button) { fontSize = Mathf.RoundToInt(30f * s) };
        stylesReady = true;
    }

    public static Texture2D MakeSolidTexture(Color color)
    {
        var tex = new Texture2D(2, 2, TextureFormat.RGBA32, false);
        tex.SetPixels(new[] { color, color, color, color });
        tex.Apply();
        return tex;
    }
}
