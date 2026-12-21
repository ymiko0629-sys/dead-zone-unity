using UnityEngine;

public class ToastUI : MonoBehaviour
{
    private static ToastUI instance;
    private static string message;
    private static float hideAt;
    private GUIStyle style;

    public static void Show(string text, float duration = 3.5f)
    {
        if (instance == null)
        {
            GameObject go = new GameObject("ToastUI");
            DontDestroyOnLoad(go);
            instance = go.AddComponent<ToastUI>();
        }
        message = text;
        hideAt = Time.unscaledTime + duration;
    }

    private void OnGUI()
    {
        if (Time.unscaledTime >= hideAt || string.IsNullOrEmpty(message)) return;
        if (style == null)
        {
            float scale = Mathf.Min(Screen.width, Screen.height) / 720f;
            style = new GUIStyle(GUI.skin.box)
            {
                fontSize = Mathf.RoundToInt(28f * scale),
                alignment = TextAnchor.MiddleCenter,
                wordWrap = true,
                padding = new RectOffset(28, 28, 18, 18)
            };
            style.normal.textColor = new Color(0.95f, 0.9f, 0.75f);
        }

        float s = Mathf.Min(Screen.width, Screen.height) / 720f;
        float w = Mathf.Min(Screen.width * 0.92f, 840f * s);
        float h = 140f * s;
        GUI.Box(new Rect((Screen.width - w) * 0.5f, Screen.height * 0.72f - h * 0.5f, w, h), message, style);
    }
}
