#if UNITY_EDITOR
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.UI;
using UnityEngine.EventSystems;

public static class GameOverUISetup
{
    [MenuItem("Tools/Setup Game UI (GameOver + Victory)")]
    static void CreateUI()
    {
        var canvasGO = GameObject.Find("GameOverCanvas");
        if (canvasGO == null)
        {
            canvasGO = new GameObject("GameOverCanvas");
            var canvas = canvasGO.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            canvas.sortingOrder = 100;
            var scaler = canvasGO.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasGO.AddComponent<GraphicRaycaster>();
        }

        if (Object.FindAnyObjectByType<EventSystem>() == null)
        {
            var es = new GameObject("EventSystem");
            es.AddComponent<EventSystem>();
            es.AddComponent<UnityEngine.InputSystem.UI.InputSystemUIInputModule>();
        }

        Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");

        DestroyChild(canvasGO, "GameOverPanel");
        DestroyChild(canvasGO, "VictoryPanel");

        var gm = Object.FindAnyObjectByType<GameManager>();

        // ── GAME OVER PANEL ──
        var goPanel = BuildPanel(canvasGO, "GameOverPanel", new Color(0f, 0f, 0f, 0.85f));
        BuildLabel(goPanel, "Title_GO",  "GAME OVER",             font, 100, FontStyle.Bold,   new Color(0.93f, 0.1f, 0.1f),   new Vector2(0, 120), new Vector2(900, 180));
        BuildLabel(goPanel, "Sub_GO",    "Un enemigo te alcanzó", font,  38, FontStyle.Normal, new Color(0.85f, 0.85f, 0.85f), new Vector2(0, 20),  new Vector2(700, 70));
        var goBtn = BuildButton(goPanel, "Btn_Retry_GO", "REINTENTAR", font, new Color(0.18f, 0.56f, 0.96f), new Vector2(0, -110), new Vector2(360, 90));
        if (gm != null) { UnityEditor.Events.UnityEventTools.AddPersistentListener(goBtn.onClick, gm.Retry); gm.gameOverPanel = goPanel; }
        goPanel.SetActive(false);

        // ── VICTORY PANEL ──
        var vicPanel = BuildPanel(canvasGO, "VictoryPanel", new Color(0f, 0f, 0f, 0.80f));
        BuildLabel(vicPanel, "Title_Vic", "VICTORY!",              font, 120, FontStyle.Bold,   new Color(1f, 0.85f, 0f),       new Vector2(0, 120), new Vector2(900, 200));
        BuildLabel(vicPanel, "Sub_Vic",   "Llegaste al objetivo",  font,  42, FontStyle.Normal, new Color(0.9f, 0.9f, 0.9f),    new Vector2(0, 10),  new Vector2(700, 80));
        var vicBtn = BuildButton(vicPanel, "Btn_Retry_Vic", "JUGAR DE NUEVO", font, new Color(0.1f, 0.7f, 0.2f), new Vector2(0, -120), new Vector2(420, 90));
        if (gm != null) { UnityEditor.Events.UnityEventTools.AddPersistentListener(vicBtn.onClick, gm.Retry); gm.victoryPanel = vicPanel; EditorUtility.SetDirty(gm); }
        vicPanel.SetActive(false);

        EditorSceneManager.MarkSceneDirty(canvasGO.scene);
        Selection.activeGameObject = canvasGO;
        Debug.Log("[GameUI] Paneles GameOver y Victory creados correctamente.");
    }

    static void DestroyChild(GameObject parent, string childName)
    {
        var t = parent.transform.Find(childName);
        if (t != null) Object.DestroyImmediate(t.gameObject);
    }

    static GameObject BuildPanel(GameObject parent, string name, Color bgColor)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        Stretch(go.AddComponent<RectTransform>());
        go.AddComponent<Image>().color = bgColor;
        return go;
    }

    static void BuildLabel(GameObject parent, string name, string text, Font font,
                           int size, FontStyle style, Color color, Vector2 pos, Vector2 sizeDelta)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = pos;
        rt.sizeDelta = sizeDelta;
        var txt = go.AddComponent<Text>();
        txt.text = text; txt.font = font; txt.fontSize = size;
        txt.fontStyle = style; txt.alignment = TextAnchor.MiddleCenter; txt.color = color;
    }

    static Button BuildButton(GameObject parent, string name, string label, Font font,
                              Color bg, Vector2 pos, Vector2 sizeDelta)
    {
        var go = new GameObject(name);
        go.transform.SetParent(parent.transform, false);
        var rt = go.AddComponent<RectTransform>();
        rt.anchoredPosition = pos; rt.sizeDelta = sizeDelta;
        go.AddComponent<Image>().color = bg;
        var btn = go.AddComponent<Button>();
        var lblGO = new GameObject("Label");
        lblGO.transform.SetParent(go.transform, false);
        Stretch(lblGO.AddComponent<RectTransform>());
        var txt = lblGO.AddComponent<Text>();
        txt.text = label; txt.font = font; txt.fontSize = 44;
        txt.fontStyle = FontStyle.Bold; txt.alignment = TextAnchor.MiddleCenter; txt.color = Color.white;
        return btn;
    }

    static void Stretch(RectTransform rt)
    {
        rt.anchorMin = Vector2.zero; rt.anchorMax = Vector2.one;
        rt.sizeDelta = Vector2.zero; rt.anchoredPosition = Vector2.zero;
    }
}
#endif
